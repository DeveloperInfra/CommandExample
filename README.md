# Command Pattern Example

A small to-do API that shows the command pattern in modern C#. Each operation is a request object with one
matching handler. Endpoints send requests through a dispatcher and never refer to a handler directly.

```text
endpoint -> ICommander.Send(request) -> LoggingBehavior -> ValidationBehavior -> handler -> ITodoRepository
```

A request and its handler live together in one file:

```csharp
public sealed record GetTodo(int Id) : IRequest<TodoItem>
{
    internal sealed class Handler(ITodoRepository repository) : IRequestHandler<GetTodo, TodoItem>
    {
        public async Task<TodoItem> Handle(GetTodo request, CancellationToken cancellationToken) =>
            await repository.Find(request.Id, cancellationToken) ?? throw new TodoNotFoundException(request.Id);
    }
}
```

The endpoint only sends the request:

```csharp
todos.MapGet("/{id:int}", (int id, ICommander commander, CancellationToken ct) =>
    commander.Send(new GetTodo(id), ct));
```

The dispatcher is written by hand because it's the point of the example. In a small real app, injecting handlers
or services straight into endpoints is simpler.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
dotnet run --project src/CommandExample.Api
```

```bash
curl -X POST http://localhost:1831/api/todos -H "Content-Type: application/json" -d '{"title":"Buy milk"}'
```

```bash
dotnet test
```

| Request | Command | Success |
|---|---|---|
| `GET /api/todos` | `GetTodos` | 200 with every item |
| `GET /api/todos/{id}` | `GetTodo` | 200 with the item |
| `POST /api/todos` | `CreateTodo` | 201 with the new item |
| `PUT /api/todos/{id}` | `UpdateTodo` | 204 |
| `DELETE /api/todos/{id}` | `DeleteTodo` | 204 |

A missing item returns 404 and a blank title returns 400. Items are kept in memory, so they are lost when the app
stops. In development, the OpenAPI document is at `/openapi/v1.json`.

## How it works

- **Requests** implement `IRequest<TResponse>`. Those with nothing to return use `Unit`, because `void` can't be a
  generic type argument.
- **Handlers** implement `IRequestHandler<TRequest, TResponse>` and are nested inside their request, so each
  operation is one file.
- **`Commander`** finds the handler for a request using dependency injection. `AddCommander` registers handlers at
  startup, and throws if a request doesn't have exactly one.
- **Behaviors** implement `IPipelineBehavior<TRequest, TResponse>` and wrap every request. `LoggingBehavior` logs
  the outcome and duration of each one. `ValidationBehavior` stops invalid requests before they reach a handler.
- **Validation rules** live on the request, which implements `IValidatable`. They apply to every caller, not just
  the HTTP endpoints.

To add an operation, create a request with a nested handler in `src/CommandExample.Domain/Todos`, then map an
endpoint in `TodoEndpoints.cs`. The handler is registered for you.

## History

The original 2015 version, for .NET Framework 4.5.1, is tagged `v1-2015`.

Three branches hold unfinished experiments from the same week. They are kept for history only, and the current code
replaces them:

- `IoC` tried out dependency injection and logging, using Simple Injector and Serilog.
- `mediator` and `func-ver` were early attempts at the dispatcher, before it had dependency injection to find handlers.

## License

[MIT](LICENSE)
