namespace CommandExample.Domain.Todos;

/// <summary>Keeps items in memory, so they are lost when the app stops. Register as a singleton.</summary>
public sealed class InMemoryTodoRepository : ITodoRepository
{
    private readonly Lock _lock = new();
    private readonly SortedDictionary<int, TodoItem> _items = [];
    private int _lastId;

    /// <inheritdoc />
    public Task<IReadOnlyList<TodoItem>> GetAll(CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<TodoItem>>([.. _items.Values]);
        }
    }

    /// <inheritdoc />
    public Task<TodoItem?> Find(int id, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            return Task.FromResult(_items.GetValueOrDefault(id));
        }
    }

    /// <inheritdoc />
    public Task<TodoItem> Add(string title, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            var item = new TodoItem(++_lastId, title, IsDone: false);
            _items.Add(item.Id, item);
            return Task.FromResult(item);
        }
    }

    /// <inheritdoc />
    public Task<bool> Update(TodoItem item, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            if (!_items.ContainsKey(item.Id))
            {
                return Task.FromResult(false);
            }

            _items[item.Id] = item;
            return Task.FromResult(true);
        }
    }

    /// <inheritdoc />
    public Task<bool> Delete(int id, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            return Task.FromResult(_items.Remove(id));
        }
    }
}
