using Pulse.Application.UseCases.Users.SeedAdministrator;

namespace Pulse.Api.Commands;

/// <summary>Runs with <c>dotnet run -- seed</c> and exits without starting the server.</summary>
public static class SeedCommand
{
    public const string Name = "seed";

    public static async Task<int> RunAsync(WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var useCase = scope.ServiceProvider.GetRequiredService<SeedAdministratorUseCase>();

        var result = await useCase.ExecuteAsync(
            app.Configuration["Administrator:Email"],
            app.Configuration["Administrator:Password"],
            CancellationToken.None);
        if (result.Errors.Count > 0)
        {
            Console.Error.WriteLine("Could not create the initial administrator. Check Administrator__Email and Administrator__Password (see .env.example).");
            foreach (var error in result.Errors)
            {
                Console.Error.WriteLine($"- {error.Message}");
            }

            return 1;
        }

        Console.WriteLine(result.Created
            ? $"Created the initial administrator {result.Email}."
            : $"The initial administrator {result.Email} already exists; nothing changed.");

        return 0;
    }
}
