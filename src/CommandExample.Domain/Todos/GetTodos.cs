using CommandExample.Domain.Commands;

namespace CommandExample.Domain.Todos;

/// <summary>A query for every to-do item.</summary>
public sealed record GetTodos : IRequest<IReadOnlyList<TodoItem>>
{
    /// <summary>Gets the items from the repository.</summary>
    /// <param name="repository">Where items are stored.</param>
    internal sealed class Handler(ITodoRepository repository) : IRequestHandler<GetTodos, IReadOnlyList<TodoItem>>
    {
        /// <inheritdoc />
        public Task<IReadOnlyList<TodoItem>> Handle(GetTodos request, CancellationToken cancellationToken) =>
            repository.GetAll(cancellationToken);
    }
}
