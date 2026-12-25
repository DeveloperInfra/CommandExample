using CommandExample.Domain.Todos;
using Microsoft.AspNetCore.Diagnostics;

namespace CommandExample.Api;

/// <summary>Turns a missing to-do item into a 404, so endpoints and handlers don't have to.</summary>
internal sealed class TodoNotFoundExceptionHandler : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not TodoNotFoundException)
        {
            return false;
        }

        await TypedResults
            .Problem(exception.Message, statusCode: StatusCodes.Status404NotFound)
            .ExecuteAsync(context);
        return true;
    }
}
