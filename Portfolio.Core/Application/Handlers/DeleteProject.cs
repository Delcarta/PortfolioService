using Microsoft.Extensions.Logging;
using Portfolio.Core.Application.Interfaces;

namespace Portfolio.Core.Application.Features.Projects;

public class DeleteProjectHandler(IProjectRepository repository, ILogger<DeleteProjectHandler> logger)
{
	public async Task<bool> HandleAsync(Guid id, CancellationToken ct)
	{
		var project = await repository.GetByIdAsync(id, ct);
		if (project is null) return false;

		await repository.DeleteAsync(project, ct);
		logger.LogInformation("Deleted portfolio project {ProjectId} with title {Title}", project.Id, project.Title);
		return true;
	}
}