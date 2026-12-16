using Microsoft.Extensions.DependencyInjection;
using Pulse.Application.UseCases.Platform.GetPlatformStatus;

namespace Pulse.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<GetPlatformStatusUseCase>();

        return services;
    }
}
