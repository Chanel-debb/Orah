using Microsoft.Extensions.Diagnostics.HealthChecks;
using Orah.Core.Health;

namespace Orah.Api.Health;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGroup("/v1")
            .MapGet("/health", GetHealthAsync)
            .WithName("getHealth")
            .Produces<HealthResponse>(StatusCodes.Status200OK)
            .Produces<HealthResponse>(StatusCodes.Status503ServiceUnavailable)
            .AllowAnonymous();

        return routes;
    }

    private static async Task<IResult> GetHealthAsync(HealthCheckService checks, CancellationToken cancellationToken)
    {
        //Ask the database if it's there 
        var report = await checks.CheckHealthAsync(check => check.Tags.Contains("database"), cancellationToken);
        var databaseState = report.Status == HealthStatus.Healthy ? HealthState.Healthy : HealthState.Unhealthy;

        // Let SystemHealth decide
        var health = new SystemHealth([
            new HealthPart(HealthPartName.Api, HealthState.Healthy),
            new HealthPart(HealthPartName.Database, databaseState),
        ]);

        //Turn into the response
        var response = new HealthResponse(health.Overall,
            health.Parts.Select(p => new HealthPartResponse(p.Name, p.State)).ToList());

        //pick the status code    
        var statusCode = health.Overall == HealthState.Healthy ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable;

        return Results.Json(response, statusCode: statusCode);
    }
}
