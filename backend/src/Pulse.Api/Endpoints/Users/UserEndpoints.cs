using System.Security.Claims;
using Pulse.Api.Authorization;
using Pulse.Application.Abstractions;
using Pulse.Application.UseCases.Users.CreateUser;
using Pulse.Application.UseCases.Users.ListUsers;
using Pulse.Application.UseCases.Users.ResetUserPassword;
using Pulse.Application.UseCases.Users.UpdateUser;

namespace Pulse.Api.Endpoints.Users;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder routes)
    {
        var users = routes.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization(AuthorizationPolicies.Administrator)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        users.MapGet("/", ListAsync)
            .WithName("ListUsers")
            .Produces<IReadOnlyList<UserResponse>>();

        users.MapPost("/", CreateAsync)
            .WithName("CreateUser")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        users.MapPut("/{id:guid}", UpdateAsync)
            .WithName("UpdateUser")
            .Produces<UserResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        users.MapPut("/{id:guid}/password", ResetPasswordAsync)
            .WithName("ResetUserPassword")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return routes;
    }

    private static async Task<IResult> ListAsync(ListUsersUseCase useCase, CancellationToken cancellationToken)
    {
        var accounts = await useCase.ExecuteAsync(cancellationToken);

        return Results.Ok(accounts.Select(UserResponse.From));
    }

    private static async Task<IResult> CreateAsync(
        CreateUserRequest request,
        CreateUserUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(
            new CreateUserInput(request.Email, request.Name, request.Role, request.Password),
            cancellationToken);

        return ToHttp(result, account => Results.Json(
            UserResponse.From(account),
            statusCode: StatusCodes.Status201Created));
    }

    private static async Task<IResult> UpdateAsync(
        Guid id,
        UpdateUserRequest request,
        ClaimsPrincipal principal,
        UpdateUserUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(
            new UpdateUserInput(principal.GetUserId(), id, request.Name, request.Role, request.IsActive),
            cancellationToken);

        return ToHttp(result, account => Results.Ok(UserResponse.From(account)));
    }

    private static async Task<IResult> ResetPasswordAsync(
        Guid id,
        ResetUserPasswordRequest request,
        ResetUserPasswordUseCase useCase,
        CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(id, request.Password, cancellationToken);

        return ToHttp(result, _ => Results.NoContent());
    }

    private static IResult ToHttp(UserAccountResult result, Func<UserAccount, IResult> onSuccess)
    {
        if (result.Account is not null)
        {
            return onSuccess(result.Account);
        }

        return result.Errors.Count == 0
            ? Results.Problem(statusCode: StatusCodes.Status404NotFound)
            : Results.ValidationProblem(result.Errors
                .GroupBy(error => error.Field, error => error.Message)
                .ToDictionary(group => group.Key, group => group.ToArray()));
    }
}
