namespace CommandExample.Domain.Todos;

/// <summary>
/// Stores to-do items. Handlers depend on this interface, so storage can be replaced without changing them.
/// </summary>
public interface ITodoRepository
{
    /// <summary>Gets every item, in ID order.</summary>
    /// <param name="cancellationToken">Signals that the caller no longer needs the result.</param>
    /// <returns>The items, or an empty list if there are none.</returns>
    Task<IReadOnlyList<TodoItem>> GetAll(CancellationToken cancellationToken);

    /// <summary>Looks for one item.</summary>
    /// <param name="id">The ID to look for.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the result.</param>
    /// <returns>The item, or <see langword="null"/> if it doesn't exist.</returns>
    Task<TodoItem?> Find(int id, CancellationToken cancellationToken);

    /// <summary>Adds an item that isn't done yet.</summary>
    /// <param name="title">What needs doing.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the result.</param>
    /// <returns>The new item, with its ID.</returns>
    Task<TodoItem> Add(string title, CancellationToken cancellationToken);

    /// <summary>Replaces the item that has the same ID.</summary>
    /// <param name="item">The new version of the item.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the result.</param>
    /// <returns><see langword="false"/> if the item doesn't exist.</returns>
    Task<bool> Update(TodoItem item, CancellationToken cancellationToken);

    /// <summary>Removes an item.</summary>
    /// <param name="id">The ID of the item to remove.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the result.</param>
    /// <returns><see langword="false"/> if the item doesn't exist.</returns>
    Task<bool> Delete(int id, CancellationToken cancellationToken);
}
