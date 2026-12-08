using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Application.Interfaces;
using Portfolio.Core.Domain.Entities;

namespace Portfolio.Api.Infrastructure.Persistence
{
	public class ProjectRepository(PortfolioDbContext dbContext) : IProjectRepository
	{
		public async Task<IReadOnlyList<ProjectItem>> GetAllAsync(string? tag, CancellationToken ct)
		{
			var query = dbContext.Projects.AsNoTracking();

			if (!string.IsNullOrWhiteSpace(tag))
			{
				query = query.Where(p => p.Tags.Contains(tag));
			}

			return await query
				.OrderByDescending(p => p.CreatedAt)
				.ToListAsync(ct);
		}

		public async Task<ProjectItem?> GetByIdAsync(Guid id, CancellationToken ct)
		{
			return await dbContext.Projects
				.FirstOrDefaultAsync(p => p.Id == id, ct);
		}

		public async Task<ProjectItem?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken ct)
		{
			return await dbContext.Projects
				.AsNoTracking()
				.FirstOrDefaultAsync(p => p.IdempotencyKey == idempotencyKey, ct);
		}

		public async Task AddAsync(ProjectItem project, CancellationToken ct)
		{
			await dbContext.Projects.AddAsync(project, ct);
			await dbContext.SaveChangesAsync(ct);
		}

		public async Task UpdateAsync(ProjectItem project, CancellationToken ct)
		{
			dbContext.Projects.Update(project);
			await dbContext.SaveChangesAsync(ct);
		}

		public async Task DeleteAsync(ProjectItem project, CancellationToken ct)
		{
			dbContext.Projects.Remove(project);
			await dbContext.SaveChangesAsync(ct);
		}
	}
}
