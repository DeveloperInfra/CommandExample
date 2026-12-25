namespace CommandExample.Domain.Commands;

/// <summary>
/// Implemented by requests that can be invalid. <see cref="ValidationBehavior{TRequest, TResponse}"/> checks them
/// before they reach their handler.
/// </summary>
public interface IValidatable
{
    /// <summary>Checks the request's own values, without looking anything up.</summary>
    /// <returns>Everything that is wrong, or nothing if the request is valid.</returns>
    IEnumerable<ValidationError> Validate();
}
