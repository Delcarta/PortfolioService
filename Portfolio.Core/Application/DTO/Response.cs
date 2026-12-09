using System;
using System.Collections.Generic;
using System.Text;

namespace Portfolio.Core.Application.DTO
{
	public class Response
	{
		public record ProjectResponse(
				Guid Id,
				string Title,
				string Description,
				string? RepoUrl,
				string? LiveUrl,
				string? ImageUrl,
				IReadOnlyList<string> Tags,
				DateTime CreatedAt);
	}
}
