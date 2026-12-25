using CommandExample.Domain.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace CommandExample.Tests;

/// <summary>Checks how requests are dispatched, and how handlers are found and validated.</summary>
public class CommanderTests
{
    [Fact]
    public async Task Send_passes_the_request_and_token_to_its_handler()
    {
        using var cancellation = new CancellationTokenSource();
        var request = new Ping("hello");
        var handler = Substitute.For<IRequestHandler<Ping, string>>();
        handler.Handle(request, cancellation.Token).Returns("hello back");
        var commander = CreateCommander(services => services.AddSingleton(handler));

        var response = await commander.Send(request, cancellation.Token);

        response.Should().Be("hello back");
    }

    [Fact]
    public async Task Send_runs_behaviors_in_registration_order_around_the_handler()
    {
        var calls = new List<string>();
        var handler = Substitute.For<IRequestHandler<Ping, string>>();
        handler.Handle(Arg.Any<Ping>(), Arg.Any<CancellationToken>()).Returns(_ =>
        {
            calls.Add("handler");
            return "pong";
        });
        var commander = CreateCommander(services => services
            .AddSingleton(handler)
            .AddSingleton<IPipelineBehavior<Ping, string>>(new RecordingBehavior("first", calls))
            .AddSingleton<IPipelineBehavior<Ping, string>>(new RecordingBehavior("second", calls)));

        await commander.Send(new Ping("hello"), TestContext.Current.CancellationToken);

        calls.Should().Equal("first before", "second before", "handler", "second after", "first after");
    }

    [Fact]
    public async Task A_behavior_can_stop_a_request_reaching_its_handler()
    {
        var handler = Substitute.For<IRequestHandler<Ping, string>>();
        var behavior = Substitute.For<IPipelineBehavior<Ping, string>>();
        behavior.Handle(Arg.Any<Ping>(), Arg.Any<Func<Task<string>>>(), Arg.Any<CancellationToken>())
            .Returns("stopped");
        var commander = CreateCommander(services => services.AddSingleton(handler).AddSingleton(behavior));

        var response = await commander.Send(new Ping("hello"), TestContext.Current.CancellationToken);

        response.Should().Be("stopped");
        handler.ReceivedCalls().Should().BeEmpty();
    }

    [Fact]
    public async Task AddCommander_finds_and_registers_handlers()
    {
        await using var provider = new ServiceCollection()
            .AddCommander([typeof(Ping), typeof(PingHandler)])
            .BuildServiceProvider();

        var response = await provider.GetRequiredService<ICommander>()
            .Send(new Ping("hello"), TestContext.Current.CancellationToken);

        response.Should().Be("hello");
    }

    [Fact]
    public void AddCommander_rejects_a_request_without_a_handler()
    {
        var act = () => new ServiceCollection().AddCommander([typeof(Ping)]);

        act.Should().Throw<InvalidOperationException>().WithMessage("*Ping has none.*");
    }

    [Fact]
    public void AddCommander_rejects_a_request_with_two_handlers()
    {
        var act = () => new ServiceCollection()
            .AddCommander([typeof(Ping), typeof(PingHandler), typeof(OtherPingHandler)]);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Ping has several:*PingHandler*OtherPingHandler*");
    }

    private static ICommander CreateCommander(Action<IServiceCollection> configure)
    {
        var services = new ServiceCollection();
        configure(services);
        return new Commander(services.BuildServiceProvider());
    }

    /// <summary>A minimal request, public so that NSubstitute can create handlers for it.</summary>
    public sealed record Ping(string Message) : IRequest<string>;

    private sealed class PingHandler : IRequestHandler<Ping, string>
    {
        public Task<string> Handle(Ping request, CancellationToken cancellationToken) =>
            Task.FromResult(request.Message);
    }

    private sealed class OtherPingHandler : IRequestHandler<Ping, string>
    {
        public Task<string> Handle(Ping request, CancellationToken cancellationToken) =>
            Task.FromResult(request.Message);
    }

    /// <summary>Records when it runs, to show the order of the pipeline.</summary>
    private sealed class RecordingBehavior(string name, List<string> calls) : IPipelineBehavior<Ping, string>
    {
        public async Task<string> Handle(Ping request, Func<Task<string>> next, CancellationToken cancellationToken)
        {
            calls.Add($"{name} before");
            var response = await next();
            calls.Add($"{name} after");
            return response;
        }
    }
}
