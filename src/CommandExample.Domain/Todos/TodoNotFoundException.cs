namespace CommandExample.Domain.Todos;

/// <summary>Thrown when a request refers to a to-do item that doesn't exist.</summary>
/// <param name="id">The ID that wasn't found.</param>
public sealed class TodoNotFoundException(int id) : Exception($"To-do item {id} was not found.");
