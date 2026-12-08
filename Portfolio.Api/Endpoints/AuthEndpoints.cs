using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.Tokens;
using Portfolio.Api.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Portfolio.Api.Endpoints;

public static class AuthEndpoints
{
	public record LoginRequest(string Username, string Password);
	public record TokenResponse(string AccessToken, DateTime ExpiresAtUtc);

	public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
	{
		app.MapPost("/api/auth/login", Login)
			.WithTags("Auth")
			.AddEndpointFilter<ValidationFilter<LoginRequest>>()
			.AllowAnonymous();
	}

	private static Results<Ok<TokenResponse>, UnauthorizedHttpResult> Login( LoginRequest request, IConfiguration configuration)
	{
		var expectedUser = configuration["AdminCredentials:Username"];
		var expectedPass = configuration["AdminCredentials:Password"];

		if (request.Username != expectedUser || request.Password != expectedPass)
		{
			return TypedResults.Unauthorized();
		}

		var secretKey = configuration["Jwt:SecretKey"]!;
		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
		var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var expires = DateTime.UtcNow.AddHours(2);

		var claims = new[]
		{
			new Claim(JwtRegisteredClaimNames.Sub, request.Username),
			new Claim(JwtRegisteredClaimNames.Jti, Guid.CreateVersion7().ToString()),
			new Claim(ClaimTypes.Role, expectedUser == "admin" ? "Admin" : "User")
		};

		var token = new JwtSecurityToken(
			issuer: configuration["Jwt:Issuer"],
			audience: configuration["Jwt:Audience"],
			claims: claims,
			expires: expires,
			signingCredentials: credentials);

		var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

		return TypedResults.Ok(new TokenResponse(tokenString, expires));
	}
}
