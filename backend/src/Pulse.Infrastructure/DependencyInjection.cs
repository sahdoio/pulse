using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pulse.Application.Abstractions;
using Pulse.Domain.Repositories;
using Pulse.Infrastructure.Identity;
using Pulse.Infrastructure.Persistence;
using Pulse.Infrastructure.Persistence.Repositories;

namespace Pulse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Pulse");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'Pulse' is missing. Set ConnectionStrings__Pulse (see .env.example).");
        }

        services.AddDbContext<PulseDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", PulseDbContext.Schema)));

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<PulseDbContext>());
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IDatabaseProbe, DatabaseProbe>();
        services.AddPulseIdentity();

        return services;
    }
}
