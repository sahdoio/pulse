using System.ComponentModel.DataAnnotations;

namespace Pulse.Api.Endpoints.Auth;

public sealed record LoginRequest(
    [Required, StringLength(256)] string Email,
    [Required, StringLength(128)] string Password);
