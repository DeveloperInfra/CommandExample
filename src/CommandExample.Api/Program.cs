using CommandExample.Api;
using CommandExample.Domain.Commands;
using CommandExample.Domain.Todos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCommander(typeof(GetTodos).Assembly);

// Logging comes first, so that it also sees the requests that validation stops.
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddSingleton<ITodoRepository, InMemoryTodoRepository>();

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<RequestValidationExceptionHandler>();
builder.Services.AddExceptionHandler<TodoNotFoundExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapTodoEndpoints();

app.Run();
