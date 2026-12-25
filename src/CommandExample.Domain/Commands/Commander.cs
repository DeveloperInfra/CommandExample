using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;

namespace CommandExample.Domain.Commands;

/// <summary>
/// The dispatcher at the center of the pattern. Finds the handler for a request in the service provider and
/// runs it inside any registered behaviors.
/// </summary>
/// <param name="services">Supplies the handlers and behaviors.</param>
internal sealed class Commander(IServiceProvider services) : ICommander
{
    /// <summary>One invoker per request type, so the reflection only happens once.</summary>
    private static readonly ConcurrentDictionary<(Type Request, Type Response), object> Invokers = new();

    /// <inheritdoc />
    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // The compiler only knows this is an IRequest<TResponse>, but handlers are registered
        // against the concrete request type. Reflection bridges that gap once per type.
        var invoker = (Invoker<TResponse>)Invokers.GetOrAdd(
            (request.GetType(), typeof(TResponse)),
            static key => Activator.CreateInstance(
                typeof(Invoker<,>).MakeGenericType(key.Request, key.Response))!);

        return invoker.Invoke(request, services, cancellationToken);
    }

    /// <summary>Lets <see cref="Send{TResponse}"/> call an invoker without knowing the concrete request type.</summary>
    /// <typeparam name="TResponse">What the request returns.</typeparam>
    private abstract class Invoker<TResponse>
    {
        /// <summary>Runs the request through its behaviors and handler.</summary>
        /// <param name="request">The request to run.</param>
        /// <param name="services">Supplies the handler and behaviors.</param>
        /// <param name="cancellationToken">Signals that the caller no longer needs the result.</param>
        /// <returns>The response to the request.</returns>
        public abstract Task<TResponse> Invoke(
            IRequest<TResponse> request,
            IServiceProvider services,
            CancellationToken cancellationToken);
    }

    /// <summary>Knows the concrete request type, so it can ask for the right handler and behaviors.</summary>
    /// <typeparam name="TRequest">The concrete request type.</typeparam>
    /// <typeparam name="TResponse">What the request returns.</typeparam>
    private sealed class Invoker<TRequest, TResponse> : Invoker<TResponse>
        where TRequest : IRequest<TResponse>
    {
        /// <inheritdoc />
        public override Task<TResponse> Invoke(
            IRequest<TResponse> request,
            IServiceProvider services,
            CancellationToken cancellationToken)
        {
            var typedRequest = (TRequest)request;
            var handler = services.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

            Func<Task<TResponse>> pipeline = () => handler.Handle(typedRequest, cancellationToken);

            // Wrap from the inside out, so the first behavior registered runs first.
            foreach (var behavior in services.GetServices<IPipelineBehavior<TRequest, TResponse>>().Reverse())
            {
                var next = pipeline;
                pipeline = () => behavior.Handle(typedRequest, next, cancellationToken);
            }

            return pipeline();
        }
    }
}
