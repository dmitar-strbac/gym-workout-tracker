namespace GymTracker.Application.Authentication.Models;

public sealed record IdentityOperationResult(
    bool Succeeded,
    IReadOnlyCollection<string> Errors)
{
    public static IdentityOperationResult Success()
    {
        return new IdentityOperationResult(true, Array.Empty<string>());
    }

    public static IdentityOperationResult Failure(IEnumerable<string> errors)
    {
        return new IdentityOperationResult(false, errors.ToArray());
    }
}
