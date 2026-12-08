using Portfolio.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Portfolio.Core.Application.Interfaces
{
	public interface IProjectRepository
	{
		Task<IReadOnlyList<ProjectItem>> GetAllAsync(string? tag, CancellationToken ct);
		Task<ProjectItem?> GetByIdAsync(Guid id, CancellationToken ct);
		Task<ProjectItem?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken ct);
		Task AddAsync(ProjectItem project, CancellationToken ct);
		Task UpdateAsync(ProjectItem project, CancellationToken ct);
		Task DeleteAsync(ProjectItem project, CancellationToken ct);
	}
}
