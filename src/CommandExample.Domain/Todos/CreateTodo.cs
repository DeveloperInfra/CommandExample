using CommandExample.Domain.Commands;

namespace CommandExample.Domain.Todos;

/// <summary>A command that adds a to-do item and returns it.</summary>
/// <param name="Title">What needs doing.</param>
public sealed record CreateTodo(string Title) : IRequest<TodoItem>, IValidatable
{
    /// <inheritdoc />
    public IEnumerable<ValidationError> Validate() => TodoTitle.Validate(Title);

    /// <summary>Adds the item to the repository.</summary>
    /// <param name="repository">Where items are stored.</param>
    internal sealed class Handler(ITodoRepository repository) : IRequestHandler<CreateTodo, TodoItem>
    {
        /// <inheritdoc />
        public Task<TodoItem> Handle(CreateTodo request, CancellationToken cancellationToken) =>
            repository.Add(request.Title, cancellationToken);
    }
}
