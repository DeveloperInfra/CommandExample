using CommandExample.Domain.Commands;
using CommandExample.Domain.Todos;
using Microsoft.Extensions.Logging;

namespace CommandExample.Tests;

/// <summary>Checks what is logged when a request succeeds or fails.</summary>
public class LoggingBehaviorTests
{
    private readonly RecordingLogger _logger = new();

    [Fact]
    public async Task Logs_success_and_returns_the_response()
    {
        var behavior = new LoggingBehavior<DeleteTodo, Unit>(_logger);

        var response = await behavior.Handle(
            new DeleteTodo(1), () => Task.FromResult(Unit.Value), TestContext.Current.CancellationToken);

        response.Should().Be(Unit.Value);
        var entry = _logger.Entries.Should().ContainSingle().Subject;
        entry.Level.Should().Be(LogLevel.Information);
        entry.Message.Should().StartWith("DeleteTodo succeeded");
    }

    [Fact]
    public async Task Logs_failure_and_rethrows()
    {
        var behavior = new LoggingBehavior<DeleteTodo, Unit>(_logger);

        var act = () => behavior.Handle(
            new DeleteTodo(1), () => throw new TodoNotFoundException(1), TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<TodoNotFoundException>();
        var entry = _logger.Entries.Should().ContainSingle().Subject;
        entry.Level.Should().Be(LogLevel.Warning);
        entry.Message.Should().StartWith("DeleteTodo failed").And.EndWith(nameof(TodoNotFoundException));
    }

    /// <summary>Records entries by hand, because <c>ILogger.Log</c> is awkward to verify with a substitute.</summary>
    private sealed class RecordingLogger : ILogger<LoggingBehavior<DeleteTodo, Unit>>
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, formatter(state, exception)));
    }
}
