namespace GymTracker.Application.Common.Exceptions;

public sealed class RequestValidationException : Exception
{
    public RequestValidationException(
        string message,
        IReadOnlyCollection<string> errors)
        : base(message)
    {
        Errors = errors;
    }

    public IReadOnlyCollection<string> Errors { get; }
}
