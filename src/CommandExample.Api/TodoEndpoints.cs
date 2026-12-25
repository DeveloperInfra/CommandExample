using CommandExample.Domain.Commands;
using CommandExample.Domain.Todos;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CommandExample.Api;

// Titles are nullable in these bodies because JSON can leave them out. The commands decide what is valid.
// The XML comments here also appear in the OpenAPI document.

/// <summary>The JSON body for creating a to-do item.</summary>
/// <param name="Title">What needs doing. Can't be blank.</param>
internal sealed record CreateTodoBody(string? Title);

/// <summary>The JSON body for updating a to-do item. The ID comes from the URL.</summary>
/// <param name="Title">What needs doing. Can't be blank.</param>
/// <param name="IsDone">Whether it has been done.</param>
internal sealed record UpdateTodoBody(string? Title, bool IsDone);

/// <summary>
/// Maps HTTP requests to commands. Endpoints only deal with HTTP: they turn the input into a request, send it and
/// choose the status code for success. The exception handlers take care of failures.
/// </summary>
internal static class TodoEndpoints
{
    /// <summary>Adds the <c>/api/todos</c> endpoints.</summary>
    /// <param name="app">The app to add them to.</param>
    public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var todos = app.MapGroup("/api/todos").WithTags("Todos");

        todos.MapGet("/", (ICommander commander, CancellationToken ct) =>
                commander.Send(new GetTodos(), ct))
            .WithSummary("Lists every to-do item.");

        todos.MapGet("/{id:int}", (int id, ICommander commander, CancellationToken ct) =>
                commander.Send(new GetTodo(id), ct))
            .WithSummary("Gets one to-do item.")
            .ProducesProblem(StatusCodes.Status404NotFound);

        todos.MapPost("/", async Task<Created<TodoItem>> (
                CreateTodoBody body, ICommander commander, CancellationToken ct) =>
            {
                var item = await commander.Send(new CreateTodo(body.Title ?? ""), ct);
                return TypedResults.Created($"/api/todos/{item.Id}", item);
            })
            .WithSummary("Creates a to-do item.")
            .ProducesValidationProblem();

        todos.MapPut("/{id:int}", async Task<NoContent> (
                int id, UpdateTodoBody body, ICommander commander, CancellationToken ct) =>
            {
                await commander.Send(new UpdateTodo(id, body.Title ?? "", body.IsDone), ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Replaces the title and status of a to-do item.")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);

        todos.MapDelete("/{id:int}", async Task<NoContent> (int id, ICommander commander, CancellationToken ct) =>
            {
                await commander.Send(new DeleteTodo(id), ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Deletes a to-do item.")
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
