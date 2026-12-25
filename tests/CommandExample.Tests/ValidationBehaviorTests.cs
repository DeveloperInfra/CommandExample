using CommandExample.Domain.Commands;
using CommandExample.Domain.Todos;

namespace CommandExample.Tests;

/// <summary>Checks that invalid requests are stopped, and which requests count as invalid.</summary>
public class ValidationBehaviorTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task An_invalid_request_never_reaches_the_next_step()
    {
        var next = Substitute.For<Func<Task<TodoItem>>>();
        var behavior = new ValidationBehavior<CreateTodo, TodoItem>();

        var act = () => behavior.Handle(new CreateTodo(" "), next, Token);

        var thrown = await act.Should().ThrowAsync<RequestValidationException>();
        thrown.Which.Errors.Should().Equal(new ValidationError("Title", "A title is required."));
        await next.DidNotReceive().Invoke();
    }

    [Fact]
    public async Task A_valid_request_continues()
    {
        var item = new TodoItem(1, "Buy milk", IsDone: false);
        var behavior = new ValidationBehavior<CreateTodo, TodoItem>();

        var response = await behavior.Handle(new CreateTodo("Buy milk"), () => Task.FromResult(item), Token);

        response.Should().Be(item);
    }

    [Fact]
    public async Task A_request_without_validation_continues()
    {
        var behavior = new ValidationBehavior<DeleteTodo, Unit>();

        var response = await behavior.Handle(new DeleteTodo(1), () => Task.FromResult(Unit.Value), Token);

        response.Should().Be(Unit.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void UpdateTodo_needs_a_title(string title)
    {
        new UpdateTodo(1, title, IsDone: false).Validate()
            .Should().Equal(new ValidationError("Title", "A title is required."));
    }
}
