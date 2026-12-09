using Portfolio.Core.Application.Interfaces;
using static Portfolio.Core.Application.DTO.Response;

namespace Portfolio.Core.Application.Features.Projects;

public class GetProjectsHandler(IProjectRepository repository)
{
	public async Task<IReadOnlyList<ProjectResponse>> HandleAsync(string? tag, CancellationToken ct)
	{
		var projects = await repository.GetAllAsync(tag, ct);

		return projects.Select(p => new ProjectResponse(
			p.Id,
			p.Title,
			p.Description,
			p.RepoUrl,
			p.LiveUrl,
			p.ImageUrl,
			p.Tags,
			p.CreatedAt)).ToList();
	}

	public async Task<ProjectResponse?> GetByIdAsync(Guid id, CancellationToken ct)
	{
		var project = await repository.GetByIdAsync(id, ct);
		if (project is null) return null;

		return new ProjectResponse(
			project.Id,
			project.Title,
			project.Description,
			project.RepoUrl,
			project.LiveUrl,
			project.ImageUrl,
			project.Tags,
			project.CreatedAt);
	}
}