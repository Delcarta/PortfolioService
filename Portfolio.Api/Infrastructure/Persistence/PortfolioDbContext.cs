using Microsoft.EntityFrameworkCore;
using Portfolio.Core.Domain.Entities;

namespace Portfolio.Api.Infrastructure.Persistence;

public class PortfolioDbContext(DbContextOptions<PortfolioDbContext> options) : DbContext(options)
{
	public DbSet<ProjectItem> Projects => Set<ProjectItem>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ProjectItem>(entity =>
		{
			entity.HasKey(p => p.Id);
			entity.Property(p => p.Id)
			.ValueGeneratedNever();

			entity.Property(p => p.Title)
				.IsRequired()
				.HasMaxLength(150);

			entity.Property(p => p.Description)
				.IsRequired()
				.HasMaxLength(1000);

			entity.Property(p => p.RepoUrl)
				.HasMaxLength(500);

			entity.Property(p => p.LiveUrl)
				.HasMaxLength(500);

			entity.Property(p => p.ImageUrl)
				.HasMaxLength(500);
		});
	}
}