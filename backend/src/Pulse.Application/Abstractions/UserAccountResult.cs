namespace Pulse.Application.Abstractions;

/// <summary>Outcome of a write to a user account: the account, or why it was rejected.</summary>
public sealed record UserAccountResult
{
    public static readonly UserAccountResult NotFound = new();

    public UserAccount? Account { get; private init; }

    public IReadOnlyList<UserAccountError> Errors { get; private init; } = [];

    public static UserAccountResult Success(UserAccount account) => new() { Account = account };

    public static UserAccountResult Rejected(params IReadOnlyList<UserAccountError> errors) => new() { Errors = errors };
}

/// <param name="Field">Input the error refers to, in camel case.</param>
public sealed record UserAccountError(string Field, string Message);
