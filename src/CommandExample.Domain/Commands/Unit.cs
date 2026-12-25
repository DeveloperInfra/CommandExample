namespace CommandExample.Domain.Commands;

/// <summary>Stands in for <c>void</c>, which can't be used as a generic type argument.</summary>
public readonly record struct Unit
{
    /// <summary>The only value of this type.</summary>
    public static readonly Unit Value = default;
}
