namespace CommandExample.Domain.Commands;

/// <summary>Thrown when a request is invalid, before it reaches its handler.</summary>
/// <param name="errors">Everything that is wrong with the request.</param>
public sealed class RequestValidationException(IReadOnlyList<ValidationError> errors)
    : Exception("The request is invalid: " + string.Join(" ", errors.Select(error => error.Message)))
{
    /// <summary>Everything that is wrong with the request.</summary>
    public IReadOnlyList<ValidationError> Errors { get; } = errors;
}
