using System.Text.Json;
using System.Text.Json.Serialization;
using Pulse.Api.Authorization;
using Pulse.Api.Commands;
using Pulse.Api.Endpoints.Auth;
using Pulse.Api.Endpoints.Platform;
using Pulse.Api.Endpoints.Users;
using Pulse.Application;
using Pulse.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddValidation();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    // Reject incomplete bodies instead of filling them with default values.
    options.SerializerOptions.RespectRequiredConstructorParameters = true;
    options.SerializerOptions.RespectNullableAnnotations = true;
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false));

    // Validation errors are keyed by field: match the names used in the request body.
    options.SerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
});

// Answer 400 to a malformed body in Development too, where the default is to throw.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddPulseAuthorization();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (args is [SeedCommand.Name])
{
    return await SeedCommand.RunAsync(app);
}

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.MapPlatformEndpoints();
app.MapAuthEndpoints();
app.MapUserEndpoints();

app.Run();

return 0;
