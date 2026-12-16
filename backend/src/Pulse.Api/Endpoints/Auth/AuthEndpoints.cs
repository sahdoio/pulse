using System.Security.Claims;
using Pulse.Api.Authorization;
using Pulse.Api.Endpoints.Users;
using Pulse.Application.UseCases.Auth.GetCurrentUser;
using Pulse.Application.UseCases.Auth.Login;
using Pulse.Application.UseCases.Auth.Logout;

namespace Pulse.Api.Endpoints.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var auth = routes.MapGroup("/api/auth").WithTags("Auth");

        auth.MapPost("/login", LoginAsync)
            .WithName("Login")
            .AllowAnonymous()
            .Produces<UserResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        auth.MapPost("/logout", LogoutAsync)
            .WithName("Logout")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        auth.MapGet("/me", GetCurrentUserAsync)
            .WithName("GetCurrentUser")
            .Produces<UserResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return routes;
    }

    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        LoginUseCase useCase,
        CancellationToken cancellationToken)
    {
        var account = await useCase.ExecuteAsync(request.Email, request.Password, cancellationToken);

        return account is null
            ? Results.Problem(
                title: "Invalid email or password.",
                statusCode: StatusCodes.Status401Unauthorized)
            : Results.Ok(UserResponse.From(account));
    }

    private static async Task<IResult> LogoutAsync(LogoutUseCase useCase, CancellationToken cancellationToken)
    {
        await useCase.ExecuteAsync(cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> GetCurrentUserAsync(
        ClaimsPrincipal principal,
        GetCurrentUserUseCase useCase,
        CancellationToken cancellationToken)
    {
        var account = await useCase.ExecuteAsync(principal.GetUserId(), cancellationToken);

        return account is null
            ? Results.Problem(statusCode: StatusCodes.Status401Unauthorized)
            : Results.Ok(UserResponse.From(account));
    }
}
