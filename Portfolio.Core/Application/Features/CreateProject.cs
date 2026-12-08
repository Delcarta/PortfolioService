using Microsoft.Extensions.Logging;
using Portfolio.Core.Application.Interfaces;
using Portfolio.Core.Domain.Entities;

namespace Portfolio.Core.Application.Features.Projects;

public record CreateProjectCommand(
	string Title,
	string Description,
	string? RepoUrl,
	string? LiveUrl,
	string? ImageUrl,
	List<string>? Tags);

public record ProjectResponse(
	Guid Id,
	string Title,
	string Description,
	string? RepoUrl,
	string? LiveUrl,
	string? ImageUrl,
	IReadOnlyList<string> Tags,
	DateTime CreatedAt);

public class CreateProjectHandler(IProjectRepository repository,ILogger<CreateProjectHandler> logger)
{
	public async Task<(ProjectResponse Response, bool AlreadyExisted)> HandleAsync(	CreateProjectCommand command, string? idempotencyKey, CancellationToken ct)
	{
		var normalizedKey = idempotencyKey?.Trim();

		if (!string.IsNullOrWhiteSpace(normalizedKey))
		{
			var existing = await repository.GetByIdempotencyKeyAsync(normalizedKey, ct);
			if (existing is not null)
			{
				logger.LogInformation("Idempotent replay detected for key {IdempotencyKey}; returning existing project {ProjectId}", normalizedKey, existing.Id);

				return (MapToResponse(existing), true);
			}
		}

		var project = new ProjectItem
		{
			IdempotencyKey = string.IsNullOrWhiteSpace(normalizedKey) ? null : normalizedKey,
			Title = command.Title.Trim(),
			Description = command.Description.Trim(),
			RepoUrl = command.RepoUrl?.Trim(),
			LiveUrl = command.LiveUrl?.Trim(),
			ImageUrl = command.ImageUrl?.Trim(),
			Tags = command.Tags ?? []
		};

		await repository.AddAsync(project, ct);

		logger.LogInformation("Created new portfolio project {ProjectId} with title {Title}", project.Id, project.Title);

		return (MapToResponse(project), false);
	}

	private static ProjectResponse MapToResponse(ProjectItem project) =>
		new(
			project.Id,
			project.Title,
			project.Description,
			project.RepoUrl,
			project.LiveUrl,
			project.ImageUrl,
			project.Tags,
			project.CreatedAt);
}