using CommandExample.Domain.Commands;

namespace CommandExample.Domain.Todos;

/// <summary>A query for one to-do item.</summary>
/// <remarks>Its handler throws <see cref="TodoNotFoundException"/> if the item doesn't exist.</remarks>
/// <param name="Id">The item's ID.</param>
public sealed record GetTodo(int Id) : IRequest<TodoItem>
{
    /// <summary>Gets the item from the repository.</summary>
    /// <param name="repository">Where items are stored.</param>
    internal sealed class Handler(ITodoRepository repository) : IRequestHandler<GetTodo, TodoItem>
    {
        /// <inheritdoc />
        public async Task<TodoItem> Handle(GetTodo request, CancellationToken cancellationToken) =>
            await repository.Find(request.Id, cancellationToken) ?? throw new TodoNotFoundException(request.Id);
    }
}
