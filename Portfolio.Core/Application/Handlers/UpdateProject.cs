using Portfolio.Core.Application.Interfaces;
using Portfolio.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Portfolio.Core.Application.Handlers
{
	public record UpdateProjectRequest(
	string Title,
	string Description,
	string? LiveUrl,
	string? RepoUrl,
	string? ImageUrl,
	List<string> Tags);

	public class UpdateProjectHandler(IProjectRepository repository)
	{
		public async Task<ProjectItem?> HandleAsync(Guid id,UpdateProjectRequest request,CancellationToken ct)
		{
			var project = await repository.GetByIdAsync(id, ct);
			if (project is null)
			{
				return null;
			}

			project.Title = request.Title;
			project.Description = request.Description;
			project.LiveUrl = request.LiveUrl;
			project.RepoUrl = request.RepoUrl;
			project.ImageUrl = request.ImageUrl;
			project.Tags = request.Tags;

			await repository.UpdateAsync(project, ct);
			return project;
		}
	}
}
