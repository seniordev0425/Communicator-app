namespace Backend.Api.Endpoints;

public static class HealthEndpoints
{
    /// <summary>
    /// Maps a basic health probe endpoint.
    /// </summary>
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapHealthChecks("/health");
        return app;
    }
}
