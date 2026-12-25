namespace CommandExample.Domain.Commands;

/// <summary>
/// Stops invalid requests before they reach their handler, whoever sends them. Requests that don't implement
/// <see cref="IValidatable"/> pass straight through.
/// </summary>
/// <typeparam name="TRequest">The request being sent.</typeparam>
/// <typeparam name="TResponse">What the request returns.</typeparam>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    /// <exception cref="RequestValidationException">The request is invalid.</exception>
    public async Task<TResponse> Handle(
        TRequest request,
        Func<Task<TResponse>> next,
        CancellationToken cancellationToken)
    {
        if (request is IValidatable validatable)
        {
            var errors = validatable.Validate().ToList();
            if (errors.Count > 0)
            {
                throw new RequestValidationException(errors);
            }
        }

        return await next();
    }
}
