namespace Rezin.Reflection;

/// <summary>
/// Exposes a property to Rezin's RTTI system (mirrors EZ_MEMBER_PROPERTY).
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = false)]
public sealed class ReflectedPropertyAttribute : Attribute
{
    /// <summary>Overrides the name shown to tools/editors; defaults to the CLR property name.</summary>
    public string? DisplayName { get; init; }
}
