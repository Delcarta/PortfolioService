using Portfolio.Api.Common;
using Portfolio.Api.Endpoints;
using Portfolio.Api.Infrastructure;
using Portfolio.Core.Application;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog from appsettings.json
builder.Host.UseSerilog((context, configuration) =>	configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddCors(options =>
{
	options.AddPolicy("FrontendPolicy", policy =>
	{
		policy.WithOrigins("http://localhost:5173", "https://www.implicitarts.net",
			"http://localhost:3000", "http://www.implicitarts.net")
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});

// Register GlobalExceptionHandler and RFC 9457 ProblemDetails
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtAuth(builder.Configuration);

var app = builder.Build();

// Logs every HTTP request. Must come first in the middleware pipeline to ensure all requests are logged, including those that result in errors or exceptions.
app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseCors("FrontendPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapProjectEndpoints();
app.MapImageKitEndpoints();
app.Run();
