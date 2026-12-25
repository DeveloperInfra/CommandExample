namespace CommandExample.Domain.Commands;

/// <summary>
/// Marks a command or query, and says what it returns. A request only carries data: the work is done by
/// its <see cref="IRequestHandler{TRequest, TResponse}"/>.
/// </summary>
/// <typeparam name="TResponse">What the handler returns, or <see cref="Unit"/> if there is nothing to return.</typeparam>
public interface IRequest<TResponse>;
