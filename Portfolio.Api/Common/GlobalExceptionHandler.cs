using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Core.Domain.Exceptions;

namespace Portfolio.Api.Common;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment environment) : IExceptionHandler
{
	public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
	{
		// Map specific domain exceptions to appropriate HTTP status codes
		var (statusCode, title) = exception switch
		{
			DomainException => (StatusCodes.Status400BadRequest, "Business rule violation"),
			KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
			UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
			_ => (StatusCodes.Status500InternalServerError, "An unexpected server error occurred.")
		};

		// Log 5xx errors as Error with stack trace; log 4xx domain errors as Warning
		if (statusCode >= 500)
		{
			logger.LogError(exception, "Unhandled server exception on {Method} {Path}",	httpContext.Request.Method,	httpContext.Request.Path);
		}
		else
		{
			logger.LogWarning("Domain/client exception on {Method} {Path}: {Message}", httpContext.Request.Method, httpContext.Request.Path, exception.Message);
		}

		var problemDetails = new ProblemDetails
		{
			Status = statusCode,
			Title = title,
			Instance = httpContext.Request.Path,
			// Only expose raw exception details in Development mode
			Detail = statusCode < 500 || environment.IsDevelopment()
				? exception.Message
				: "Please contact support with the trace ID."
		};

		problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

		httpContext.Response.StatusCode = statusCode;
		await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

		return true; // Signals that the exception has been handled
	}
}