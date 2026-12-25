using CommandExample.Domain.Commands;

namespace CommandExample.Domain.Todos;

/// <summary>A command that replaces the title and status of a to-do item.</summary>
/// <remarks>Its handler throws <see cref="TodoNotFoundException"/> if the item doesn't exist.</remarks>
/// <param name="Id">The item's ID.</param>
/// <param name="Title">What needs doing.</param>
/// <param name="IsDone">Whether it has been done.</param>
public sealed record UpdateTodo(int Id, string Title, bool IsDone) : IRequest<Unit>, IValidatable
{
    /// <inheritdoc />
    public IEnumerable<ValidationError> Validate() => TodoTitle.Validate(Title);

    /// <summary>Saves the new values to the repository.</summary>
    /// <param name="repository">Where items are stored.</param>
    internal sealed class Handler(ITodoRepository repository) : IRequestHandler<UpdateTodo, Unit>
    {
        /// <inheritdoc />
        public async Task<Unit> Handle(UpdateTodo request, CancellationToken cancellationToken)
        {
            var item = new TodoItem(request.Id, request.Title, request.IsDone);

            return await repository.Update(item, cancellationToken)
                ? Unit.Value
                : throw new TodoNotFoundException(request.Id);
        }
    }
}
