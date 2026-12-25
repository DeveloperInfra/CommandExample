using System.Text.Json;
using CommandExample.Domain.Commands;
using Microsoft.AspNetCore.Diagnostics;

namespace CommandExample.Api;

/// <summary>Turns an invalid request into a 400 that lists the errors for each property.</summary>
internal sealed class RequestValidationExceptionHandler : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not RequestValidationException invalid)
        {
            return false;
        }

        // Use the same property names as the JSON body.
        var errors = invalid.Errors
            .GroupBy(error => JsonNamingPolicy.CamelCase.ConvertName(error.Property), error => error.Message)
            .ToDictionary(group => group.Key, group => group.ToArray());

        await TypedResults.ValidationProblem(errors).ExecuteAsync(context);
        return true;
    }
}
