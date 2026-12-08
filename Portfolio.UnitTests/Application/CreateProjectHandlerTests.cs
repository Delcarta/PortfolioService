using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Portfolio.Core.Application.Features.Projects;
using Portfolio.Core.Application.Interfaces;
using Portfolio.Core.Domain.Entities;

namespace Portfolio.UnitTests.Application;

public class CreateProjectHandlerTests
{
	private readonly IProjectRepository _repository = Substitute.For<IProjectRepository>();
	private readonly CreateProjectHandler _handler;

	public CreateProjectHandlerTests()
	{
		// NullLogger avoids noisy mock setup for ILogger<T>
		_handler = new CreateProjectHandler(_repository, NullLogger<CreateProjectHandler>.Instance);
	}

	[Fact]
	public async Task HandleAsync_WhenKeyIsNew_CreatesAndReturnsProject()
	{
		// Arrange
		var key = Guid.CreateVersion7().ToString();
		var imageUrl = "https://cdn.example.com/project.png";
		var command = new CreateProjectCommand("URL Shortener", "C# API", "https://github.com", null, imageUrl, ["C#"]);
		_repository.GetByIdempotencyKeyAsync(key, Arg.Any<CancellationToken>())
			.Returns((ProjectItem?)null);

		// Act
		var (response, alreadyExisted) = await _handler.HandleAsync(command, key, CancellationToken.None);

		// Assert
		Assert.False(alreadyExisted);
		Assert.Equal("URL Shortener", response.Title);
		Assert.Equal(imageUrl, response.ImageUrl);
		await _repository.Received(1).AddAsync(Arg.Is<ProjectItem>(p => p.IdempotencyKey == key && p.ImageUrl == imageUrl), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task HandleAsync_WhenIdempotencyKeyExists_ReturnsExistingWithoutInserting()
	{
		// Arrange
		var key = Guid.CreateVersion7().ToString();
		var existingProject = new ProjectItem
		{
			Id = Guid.CreateVersion7(),
			IdempotencyKey = key,
			Title = "Existing Project",
			Description = "Already saved",
			ImageUrl = "https://cdn.example.com/existing.png"
		};
		var command = new CreateProjectCommand("Duplicate Title", "Ignored", null, null, null, null);

		_repository.GetByIdempotencyKeyAsync(key, Arg.Any<CancellationToken>())
			.Returns(existingProject);

		// Act
		var (response, alreadyExisted) = await _handler.HandleAsync(command, key, CancellationToken.None);

		// Assert
		Assert.True(alreadyExisted);
		Assert.Equal(existingProject.Id, response.Id);
		Assert.Equal("Existing Project", response.Title);
		Assert.Equal(existingProject.ImageUrl, response.ImageUrl);
		await _repository.DidNotReceive().AddAsync(Arg.Any<ProjectItem>(), Arg.Any<CancellationToken>());
	}
}