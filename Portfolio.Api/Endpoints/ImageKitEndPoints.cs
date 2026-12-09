using System.Security.Cryptography;
using System.Text;

namespace Portfolio.Api.Endpoints;

public static class ImageKitEndpoints
{
	public static void MapImageKitEndpoints(this IEndpointRouteBuilder app)
	{
		app.MapGet("/api/imagekit/auth", GetImageKitAuth)
			.RequireAuthorization()
			.WithTags("ImageKit")
			.Produces(StatusCodes.Status200OK)
			.ProducesProblem(StatusCodes.Status500InternalServerError);
	}

	private static Task<IResult> GetImageKitAuth(IConfiguration config)
	{
		var publicKey = config["ImageKit:PublicKey"];
		var privateKey = config["ImageKit:PrivateKey"];

		if (string.IsNullOrWhiteSpace(publicKey) || string.IsNullOrWhiteSpace(privateKey))
		{
			var problemResult = Results.Problem(
				detail: "ImageKit credentials are not configured.",
				statusCode: StatusCodes.Status500InternalServerError);

			return Task.FromResult(problemResult);
		}

		var token = Guid.NewGuid().ToString();
		var expire = DateTimeOffset.UtcNow.AddMinutes(10).ToUnixTimeSeconds();

		using var hmac = new HMACSHA1(Encoding.UTF8.GetBytes(privateKey));
		var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{token}{expire}"));
		var signature = Convert.ToHexString(hash).ToLowerInvariant();

		var okResult = Results.Ok(new
		{
			token,
			expire,
			signature,
			publicKey,
			folder = "/ProjectImages"
		});

		return Task.FromResult(okResult);
	}
}