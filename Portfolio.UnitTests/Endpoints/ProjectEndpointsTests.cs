using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;
using Portfolio.Api.Endpoints;
using Portfolio.Core.Application;
using Portfolio.Core.Application.Features.Projects;
using Portfolio.Core.Application.Handlers;
using Portfolio.Core.Application.Interfaces;
using Portfolio.Core.Domain.Entities;

namespace Portfolio.UnitTests.Endpoints;

public class ProjectEndpointsTests
{
	private static readonly Guid ProjectId = Guid.CreateVersion7();

	[Fact]
	public async Task GetProjects_ReturnsProjectsFilteredByTag()
	{
		var repository = Substitute.For<IProjectRepository>();
		repository.GetAllAsync("C#", Arg.Any<CancellationToken>()).Returns([CreateProject()]);
		using var server = CreateServer(repository);
		using var client = CreateClient(server);

		var response = await client.GetAsync("/api/projects?tag=C%23");
		var projects = await response.Content.ReadFromJsonAsync<JsonElement[]>();

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Single(projects!);
		Assert.Equal("Demo", projects[0].GetProperty("title").GetString());
		await repository.Received(1).GetAllAsync("C#", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetProjectById_WhenFound_ReturnsProject()
	{
		var repository = Substitute.For<IProjectRepository>();
		repository.GetByIdAsync(ProjectId, Arg.Any<CancellationToken>()).Returns(CreateProject());
		using var server = CreateServer(repository);
		using var client = CreateClient(server);

		var response = await client.GetAsync($"/api/projects/{ProjectId}");
		var project = await response.Content.ReadFromJsonAsync<JsonElement>();

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Equal(ProjectId, project.GetProperty("id").GetGuid());
	}

	[Fact]
	public async Task GetProjectById_WhenMissing_ReturnsNotFound()
	{
		var repository = Substitute.For<IProjectRepository>();
		using var server = CreateServer(repository);
		using var client = CreateClient(server);

		var response = await client.GetAsync($"/api/projects/{ProjectId}");

		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
	}

	[Fact]
	public async Task CreateProject_WithValidRequest_ReturnsCreatedAndPersistsProject()
	{
		var repository = Substitute.For<IProjectRepository>();
		using var server = CreateServer(repository);
		using var client = CreateClient(server);
		var command = new CreateProjectCommand("New Project", "A description", null, null, null, ["C#"]);

		var response = await client.PostAsJsonAsync("/api/projects", command);
		var project = await response.Content.ReadFromJsonAsync<JsonElement>();

		Assert.Equal(HttpStatusCode.Created, response.StatusCode);
		Assert.Equal("New Project", project.GetProperty("title").GetString());
		Assert.Equal($"/api/projects/{project.GetProperty("id").GetGuid()}", response.Headers.Location?.OriginalString);
		await repository.Received(1).AddAsync(Arg.Is<ProjectItem>(p => p.Title == "New Project" && p.Tags.Contains("C#")), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task CreateProject_WhenIdempotencyKeyAlreadyExists_ReturnsExistingProject()
	{
		var repository = Substitute.For<IProjectRepository>();
		var existing = CreateProject();
		repository.GetByIdempotencyKeyAsync("request-1", Arg.Any<CancellationToken>()).Returns(existing);
		using var server = CreateServer(repository);
		using var client = CreateClient(server);
		client.DefaultRequestHeaders.Add("Idempotency-Key", "request-1");

		var response = await client.PostAsJsonAsync("/api/projects", new CreateProjectCommand("Duplicate", "Ignored", null, null, null, []));
		var project = await response.Content.ReadFromJsonAsync<JsonElement>();

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Equal(ProjectId, project.GetProperty("id").GetGuid());
		await repository.DidNotReceive().AddAsync(Arg.Any<ProjectItem>(), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task CreateProject_WithInvalidRequest_ReturnsValidationProblemWithoutPersisting()
	{
		var repository = Substitute.For<IProjectRepository>();
		using var server = CreateServer(repository);
		using var client = CreateClient(server);

		var response = await client.PostAsJsonAsync("/api/projects", new CreateProjectCommand("", "", "not-a-url", null, null, []));

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		await repository.DidNotReceive().AddAsync(Arg.Any<ProjectItem>(), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task UpdateProject_WithValidRequest_ReturnsUpdatedProjectAndPersistsChanges()
	{
		var repository = Substitute.For<IProjectRepository>();
		var existing = CreateProject();
		repository.GetByIdAsync(ProjectId, Arg.Any<CancellationToken>()).Returns(existing);
		using var server = CreateServer(repository);
		using var client = CreateClient(server);
		var request = new UpdateProjectRequest("Updated Project", "Updated description", null, null, null, ["API"]);

		var response = await client.PutAsJsonAsync($"/api/projects/{ProjectId}", request);
		var project = await response.Content.ReadFromJsonAsync<JsonElement>();

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Equal("Updated Project", project.GetProperty("title").GetString());
		Assert.Equal("Updated description", project.GetProperty("description").GetString());
		await repository.Received(1).UpdateAsync(Arg.Is<ProjectItem>(p => p.Id == ProjectId && p.Title == "Updated Project" && p.Tags.SequenceEqual(new[] { "API" })), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task UpdateProject_WhenMissing_ReturnsNotFound()
	{
		var repository = Substitute.For<IProjectRepository>();
		using var server = CreateServer(repository);
		using var client = CreateClient(server);

		var response = await client.PutAsJsonAsync($"/api/projects/{ProjectId}", new UpdateProjectRequest("Updated", "Description", null, null, null, []));

		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
		await repository.DidNotReceive().UpdateAsync(Arg.Any<ProjectItem>(), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task UpdateProject_WithInvalidRequest_ReturnsValidationProblemWithoutUpdating()
	{
		var repository = Substitute.For<IProjectRepository>();
		using var server = CreateServer(repository);
		using var client = CreateClient(server);

		var response = await client.PutAsJsonAsync($"/api/projects/{ProjectId}", new UpdateProjectRequest("", "", null, null, null, []));

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		await repository.DidNotReceive().UpdateAsync(Arg.Any<ProjectItem>(), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task DeleteProject_WhenFound_ReturnsNoContentAndDeletesProject()
	{
		var repository = Substitute.For<IProjectRepository>();
		repository.GetByIdAsync(ProjectId, Arg.Any<CancellationToken>()).Returns(CreateProject());
		using var server = CreateServer(repository);
		using var client = CreateClient(server);

		var response = await client.DeleteAsync($"/api/projects/{ProjectId}");

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
		await repository.Received(1).DeleteAsync(Arg.Is<ProjectItem>(p => p.Id == ProjectId), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task DeleteProject_WhenMissing_ReturnsNotFound()
	{
		var repository = Substitute.For<IProjectRepository>();
		using var server = CreateServer(repository);
		using var client = CreateClient(server);

		var response = await client.DeleteAsync($"/api/projects/{ProjectId}");

		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
		await repository.DidNotReceive().DeleteAsync(Arg.Any<ProjectItem>(), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task ProtectedProjectRoute_WithoutAuthentication_ReturnsUnauthorized()
	{
		var repository = Substitute.For<IProjectRepository>();
		using var server = CreateServer(repository);
		using var client = server.CreateClient();

		var response = await client.DeleteAsync($"/api/projects/{ProjectId}");

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	private static ProjectItem CreateProject() => new()
	{
		Id = ProjectId,
		Title = "Demo",
		Description = "Demo project",
		Tags = ["C#"]
	};

	private static HttpClient CreateClient(TestServer server)
	{
		var client = server.CreateClient();
		client.DefaultRequestHeaders.Add("X-Test-Auth", "true");
		return client;
	}

	private static TestServer CreateServer(IProjectRepository repository) => new(
		new WebHostBuilder()
			.ConfigureServices(services =>
			{
				services.AddRouting();
				services.AddLogging();
				services.AddAuthentication("Test")
					.AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>("Test", _ => { });
				services.AddAuthorization();
				services.AddApplication();
				services.AddScoped<UpdateProjectHandler>();
				services.AddSingleton(repository);
			})
			.Configure(app =>
			{
				app.UseRouting();
				app.UseAuthentication();
				app.UseAuthorization();
				app.UseEndpoints(endpoints => endpoints.MapProjectEndpoints());
			}));

	private sealed class TestAuthenticationHandler(
		IOptionsMonitor<AuthenticationSchemeOptions> options,
		ILoggerFactory logger,
		UrlEncoder encoder)
		: AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
	{
		protected override Task<AuthenticateResult> HandleAuthenticateAsync()
		{
			if (!Request.Headers.ContainsKey("X-Test-Auth"))
			{
				return Task.FromResult(AuthenticateResult.NoResult());
			}

			var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, "test-user")], Scheme.Name);
			var principal = new ClaimsPrincipal(identity);
			var ticket = new AuthenticationTicket(principal, Scheme.Name);
			return Task.FromResult(AuthenticateResult.Success(ticket));
		}
	}
}
