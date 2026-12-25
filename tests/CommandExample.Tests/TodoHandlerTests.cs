using CommandExample.Domain.Commands;
using CommandExample.Domain.Todos;

namespace CommandExample.Tests;

/// <summary>Checks each handler on its own, with a substitute for the repository.</summary>
public class TodoHandlerTests
{
    private readonly ITodoRepository _repository = Substitute.For<ITodoRepository>();
    private readonly TodoItem _item = new(1, "Buy milk", IsDone: false);

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetTodos_returns_every_item()
    {
        _repository.GetAll(Token).Returns([_item]);

        var items = await new GetTodos.Handler(_repository).Handle(new GetTodos(), Token);

        items.Should().Equal(_item);
    }

    [Fact]
    public async Task GetTodo_returns_the_item()
    {
        _repository.Find(1, Token).Returns(_item);

        var item = await new GetTodo.Handler(_repository).Handle(new GetTodo(1), Token);

        item.Should().Be(_item);
    }

    [Fact]
    public async Task GetTodo_throws_when_the_item_is_missing()
    {
        _repository.Find(1, Token).Returns((TodoItem?)null);

        var act = () => new GetTodo.Handler(_repository).Handle(new GetTodo(1), Token);

        await act.Should().ThrowAsync<TodoNotFoundException>();
    }

    [Fact]
    public async Task CreateTodo_adds_and_returns_the_item()
    {
        _repository.Add("Buy milk", Token).Returns(_item);

        var item = await new CreateTodo.Handler(_repository).Handle(new CreateTodo("Buy milk"), Token);

        item.Should().Be(_item);
    }

    [Fact]
    public async Task UpdateTodo_saves_the_new_values()
    {
        var updated = new TodoItem(1, "Buy oat milk", IsDone: true);
        _repository.Update(updated, Token).Returns(true);

        var result = await new UpdateTodo.Handler(_repository)
            .Handle(new UpdateTodo(1, "Buy oat milk", IsDone: true), Token);

        result.Should().Be(Unit.Value);
        await _repository.Received(1).Update(updated, Token);
    }

    [Fact]
    public async Task UpdateTodo_throws_when_the_item_is_missing()
    {
        _repository.Update(Arg.Any<TodoItem>(), Token).Returns(false);

        var act = () => new UpdateTodo.Handler(_repository).Handle(new UpdateTodo(1, "Buy milk", false), Token);

        await act.Should().ThrowAsync<TodoNotFoundException>();
    }

    [Fact]
    public async Task DeleteTodo_removes_the_item()
    {
        _repository.Delete(1, Token).Returns(true);

        var result = await new DeleteTodo.Handler(_repository).Handle(new DeleteTodo(1), Token);

        result.Should().Be(Unit.Value);
        await _repository.Received(1).Delete(1, Token);
    }

    [Fact]
    public async Task DeleteTodo_throws_when_the_item_is_missing()
    {
        _repository.Delete(1, Token).Returns(false);

        var act = () => new DeleteTodo.Handler(_repository).Handle(new DeleteTodo(1), Token);

        await act.Should().ThrowAsync<TodoNotFoundException>();
    }
}
