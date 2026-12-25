using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace CommandExample.Domain.Commands;

/// <summary>Logs the outcome and duration of every request, without any handler knowing about it.</summary>
/// <remarks>Only the request's name is logged, because its contents may be private.</remarks>
/// <typeparam name="TRequest">The request being sent.</typeparam>
/// <typeparam name="TResponse">What the request returns.</typeparam>
/// <param name="logger">Receives one entry per request.</param>
public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> Handle(
        TRequest request,
        Func<Task<TResponse>> next,
        CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;
        var started = Stopwatch.GetTimestamp();

        try
        {
            var response = await next();
            logger.LogInformation(
                "{Request} succeeded in {ElapsedMs:0.000} ms",
                name, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            return response;
        }
        catch (Exception exception)
        {
            logger.LogWarning(
                "{Request} failed in {ElapsedMs:0.000} ms with {Exception}",
                name, Stopwatch.GetElapsedTime(started).TotalMilliseconds, exception.GetType().Name);
            throw;
        }
    }
}
