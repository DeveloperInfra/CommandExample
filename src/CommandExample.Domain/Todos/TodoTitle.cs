using CommandExample.Domain.Commands;

namespace CommandExample.Domain.Todos;

/// <summary>The rules for a to-do item's title, shared by every command that sets one.</summary>
internal static class TodoTitle
{
    /// <summary>Checks a title.</summary>
    /// <param name="title">The title to check.</param>
    /// <returns>Everything that is wrong, or nothing if the title is valid.</returns>
    public static IEnumerable<ValidationError> Validate(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            yield return new ValidationError(nameof(TodoItem.Title), "A title is required.");
        }
    }
}
