namespace CommandExample.Domain.Commands;

/// <summary>
/// Wraps requests on their way to the handler, for concerns that apply to many requests, such as logging or
/// validation.
/// </summary>
/// <remarks>Behaviors run in the order they are registered, outermost first.</remarks>
/// <typeparam name="TRequest">The request being sent.</typeparam>
/// <typeparam name="TResponse">What the request returns.</typeparam>
public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>Runs code before or after the rest of the pipeline, or instead of it.</summary>
    /// <param name="request">The request being sent.</param>
    /// <param name="next">
    /// Runs the next behavior, or the handler if there are none left. Not calling it stops the request there.
    /// </param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the result.</param>
    /// <returns>The response to pass back towards the caller.</returns>
    Task<TResponse> Handle(TRequest request, Func<Task<TResponse>> next, CancellationToken cancellationToken);
}
