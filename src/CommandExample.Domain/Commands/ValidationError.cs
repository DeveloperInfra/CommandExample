namespace CommandExample.Domain.Commands;

/// <summary>One thing that is wrong with a request.</summary>
/// <param name="Property">The name of the invalid property.</param>
/// <param name="Message">What is wrong with it, in words an API user can act on.</param>
public sealed record ValidationError(string Property, string Message);
