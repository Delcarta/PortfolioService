using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Portfolio.Core.Application.Features.Projects;

namespace Portfolio.Core.Application;

public static class DependencyInjection
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddScoped<CreateProjectHandler>();
		services.AddScoped<GetProjectsHandler>();
		services.AddScoped<DeleteProjectHandler>();

		services.AddValidatorsFromAssemblyContaining<CreateProjectValidator>();

		return services;
	}
}
