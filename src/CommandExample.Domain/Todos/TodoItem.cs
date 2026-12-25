namespace CommandExample.Domain.Todos;

/// <summary>Something to be done.</summary>
/// <param name="Id">Identifies the item. Assigned when it is created.</param>
/// <param name="Title">What needs doing.</param>
/// <param name="IsDone">Whether it has been done.</param>
public sealed record TodoItem(int Id, string Title, bool IsDone);
