using System;
using System.Collections.Generic;
using System.Text;

namespace Portfolio.Core.Domain.Entities
{
	public class ProjectItem
	{
		// Generates a time-ordered, sequential GUID
		public Guid Id { get; set; } = Guid.CreateVersion7();
		public string? IdempotencyKey { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string? RepoUrl { get; set; }
		public string? LiveUrl { get; set; }
		public string? ImageUrl { get; set; }
		public List<string> Tags { get; set; } = [];
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
