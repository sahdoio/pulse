using Microsoft.Extensions.DependencyInjection;
using Pulse.Application.UseCases.Auth.GetCurrentUser;
using Pulse.Application.UseCases.Auth.Login;
using Pulse.Application.UseCases.Auth.Logout;
using Pulse.Application.UseCases.Platform.GetPlatformStatus;
using Pulse.Application.UseCases.Users.CreateUser;
using Pulse.Application.UseCases.Users.ListUsers;
using Pulse.Application.UseCases.Users.ResetUserPassword;
using Pulse.Application.UseCases.Users.SeedAdministrator;
using Pulse.Application.UseCases.Users.UpdateUser;

namespace Pulse.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<GetPlatformStatusUseCase>();

        services.AddScoped<LoginUseCase>();
        services.AddScoped<LogoutUseCase>();
        services.AddScoped<GetCurrentUserUseCase>();

        services.AddScoped<ListUsersUseCase>();
        services.AddScoped<CreateUserUseCase>();
        services.AddScoped<UpdateUserUseCase>();
        services.AddScoped<ResetUserPasswordUseCase>();
        services.AddScoped<SeedAdministratorUseCase>();

        return services;
    }
}
