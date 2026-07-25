namespace Rezin.Reflection;

/// <summary>
/// Marks a class as participating in Rezin's RTTI system (mirrors EZ_BEGIN_DYNAMIC_REFLECTED_TYPE).
/// Only types carrying this attribute are picked up by <see cref="RttiRegistry"/> scans.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ReflectedAttribute : Attribute
{
    /// <summary>Editor-facing grouping, e.g. "Rendering" or "Gameplay".</summary>
    public string Category { get; init; } = string.Empty;
}
