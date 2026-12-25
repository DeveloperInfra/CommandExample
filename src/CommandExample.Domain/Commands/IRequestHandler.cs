namespace CommandExample.Domain.Commands;

/// <summary>Does the work for one type of request. Every request type has exactly one handler.</summary>
/// <typeparam name="TRequest">The request this handles.</typeparam>
/// <typeparam name="TResponse">What the request returns.</typeparam>
public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>Carries out the request.</summary>
    /// <param name="request">The request to carry out.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the result.</param>
    /// <returns>The response to the request.</returns>
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
