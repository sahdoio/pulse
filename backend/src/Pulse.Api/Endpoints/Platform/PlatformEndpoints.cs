using Pulse.Application.UseCases.Platform.GetPlatformStatus;

namespace Pulse.Api.Endpoints.Platform;

public static class PlatformEndpoints
{
    public static IEndpointRouteBuilder MapPlatformEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/status", GetStatusAsync)
            .WithName("GetPlatformStatus")
            .WithTags("Platform")
            .AllowAnonymous()
            .Produces<PlatformStatusResponse>()
            .Produces<PlatformStatusResponse>(StatusCodes.Status503ServiceUnavailable);

        return routes;
    }

    private static async Task<IResult> GetStatusAsync(
        GetPlatformStatusUseCase useCase,
        CancellationToken cancellationToken)
    {
        var status = await useCase.ExecuteAsync(cancellationToken);
        var response = new PlatformStatusResponse(
            status.IsHealthy ? "healthy" : "unhealthy",
            status.DatabaseAvailable ? "available" : "unavailable",
            status.CheckedAt);

        return Results.Json(
            response,
            statusCode: status.IsHealthy
                ? StatusCodes.Status200OK
                : StatusCodes.Status503ServiceUnavailable);
    }
}
