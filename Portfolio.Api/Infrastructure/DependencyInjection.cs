using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Portfolio.Api.Common;
using Portfolio.Api.Infrastructure.Persistence;
using Portfolio.Core.Application.Interfaces;
using System.Text;

namespace Portfolio.Api.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
		{
			var connectionString = configuration.GetConnectionString("DefaultConnection")
				?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

			services.AddDbContext<PortfolioDbContext>(options => options.UseSqlServer(connectionString));

			services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

			services.AddScoped<IProjectRepository, ProjectRepository>();

			return services;
		}
		public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration configuration)
		{
			var secretKey = configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured.");

			services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
				.AddJwtBearer(options =>
				{
					options.TokenValidationParameters = new TokenValidationParameters
					{
						ValidateIssuer = true,
						ValidateAudience = true,
						ValidateLifetime = true,
						ValidateIssuerSigningKey = true,
						ValidIssuer = configuration["Jwt:Issuer"],
						ValidAudience = configuration["Jwt:Audience"],
						IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
						ClockSkew = TimeSpan.Zero
					};
				});

			services.AddAuthorization();

			return services;
		}
	}
}
