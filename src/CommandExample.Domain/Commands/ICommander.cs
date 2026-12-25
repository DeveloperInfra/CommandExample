namespace CommandExample.Domain.Commands;

/// <summary>Sends a request to its handler, so callers never need to know which handler that is.</summary>
public interface ICommander
{
    /// <summary>Sends a request through the pipeline to its handler.</summary>
    /// <typeparam name="TResponse">What the request returns. The compiler infers it from the request.</typeparam>
    /// <param name="request">The command or query to send.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the result.</param>
    /// <returns>The handler's response.</returns>
    /// <exception cref="InvalidOperationException">No handler is registered for the request.</exception>
    /// <example>
    /// <code>
    /// TodoItem item = await commander.Send(new GetTodo(1), cancellationToken);
    /// </code>
    /// </example>
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
