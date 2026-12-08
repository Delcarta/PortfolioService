using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Common;
using Portfolio.Core.Application.Features.Projects;

namespace Portfolio.Api.Endpoints;

public static class ProjectEndpoints
{
	public static void MapProjectEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/projects").WithTags("Projects");

		// Public endpoints
		group.MapGet("/", GetAllProjects).AllowAnonymous();
		group.MapGet("/{id:guid}", GetProjectById).AllowAnonymous();

		// JWT-protected endpoints
		var protectedGroup = group.MapGroup("").RequireAuthorization();

		protectedGroup.MapPost("/", CreateProject).AddEndpointFilter<ValidationFilter<CreateProjectCommand>>();

		protectedGroup.MapDelete("/{id:guid}", DeleteProject);
	}

	private static async Task<Ok<IReadOnlyList<ProjectResponse>>> GetAllProjects(string? tag,GetProjectsHandler handler,CancellationToken ct)
	{
		var projects = await handler.HandleAsync(tag, ct);
		return TypedResults.Ok(projects);
	}

	private static async Task<Results<Ok<ProjectResponse>, NotFound>> GetProjectById(Guid id,GetProjectsHandler handler,CancellationToken ct)
	{
		var project = await handler.GetByIdAsync(id, ct);
		return project is not null
			? TypedResults.Ok(project)
			: TypedResults.NotFound();
	}

	private static async Task<Results<Created<ProjectResponse>, Ok<ProjectResponse>>> CreateProject([FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,CreateProjectCommand command,
		CreateProjectHandler handler,
		CancellationToken ct)
	{
		var (result, alreadyExisted) = await handler.HandleAsync(command, idempotencyKey, ct);

		return alreadyExisted
			? TypedResults.Ok(result)
			: TypedResults.Created($"/api/projects/{result.Id}", result);
	}

	private static async Task<Results<NoContent, NotFound>> DeleteProject(Guid id,DeleteProjectHandler handler,	CancellationToken ct)
	{
		var deleted = await handler.HandleAsync(id, ct);
		return deleted
			? TypedResults.NoContent()
			: TypedResults.NotFound();
	}
}