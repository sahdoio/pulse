using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Pulse.Domain.Users;

namespace Pulse.Api.Authorization;

public static class AuthorizationPolicies
{
    public const string Administrator = nameof(Administrator);

    /// <summary>Every endpoint requires a session unless it explicitly allows anonymous access.</summary>
    public static IServiceCollection AddPulseAuthorization(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Administrator, policy => policy.RequireRole(nameof(UserRole.Administrator)));

        return services;
    }

    public static Guid GetUserId(this ClaimsPrincipal principal) =>
        Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
