using CommandExample.Domain.Commands;

namespace CommandExample.Domain.Todos;

/// <summary>A command that removes a to-do item.</summary>
/// <remarks>Its handler throws <see cref="TodoNotFoundException"/> if the item doesn't exist.</remarks>
/// <param name="Id">The item's ID.</param>
public sealed record DeleteTodo(int Id) : IRequest<Unit>
{
    /// <summary>Removes the item from the repository.</summary>
    /// <param name="repository">Where items are stored.</param>
    internal sealed class Handler(ITodoRepository repository) : IRequestHandler<DeleteTodo, Unit>
    {
        /// <inheritdoc />
        public async Task<Unit> Handle(DeleteTodo request, CancellationToken cancellationToken) =>
            await repository.Delete(request.Id, cancellationToken)
                ? Unit.Value
                : throw new TodoNotFoundException(request.Id);
    }
}
