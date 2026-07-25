namespace Rezin.Reflection;

/// <summary>
/// Runtime type information for a single reflected class (mirrors ezRTTI).
/// Built once by <see cref="RttiRegistry"/> and cached for the lifetime of the process.
/// </summary>
public sealed class RttiType
{
    public Type ClrType { get; }
    public string TypeName { get; }
    public string Category { get; }
    public RttiType? ParentType { get; internal set; }
    public IReadOnlyList<RttiProperty> Properties { get; }

    private readonly Func<object>? _allocator;

    internal RttiType(Type clrType, string category, IReadOnlyList<RttiProperty> properties, Func<object>? allocator)
    {
        ClrType = clrType;
        TypeName = clrType.Name;
        Category = category;
        Properties = properties;
        _allocator = allocator;
    }

    public bool CanCreateInstance => _allocator is not null;

    public object CreateInstance()
    {
        if (_allocator is null)
        {
            throw new InvalidOperationException($"Type '{TypeName}' has no public parameterless constructor.");
        }

        return _allocator();
    }

    public bool IsDerivedFrom(RttiType other)
    {
        for (var current = this; current is not null; current = current.ParentType)
        {
            if (ReferenceEquals(current, other))
            {
                return true;
            }
        }

        return false;
    }

    public bool IsDerivedFrom<T>() => ClrType.IsAssignableTo(typeof(T));

    /// <summary>All properties declared on this type or inherited from a reflected parent.</summary>
    public IEnumerable<RttiProperty> AllProperties()
    {
        for (var current = this; current is not null; current = current.ParentType)
        {
            foreach (var property in current.Properties)
            {
                yield return property;
            }
        }
    }

    public override string ToString() => TypeName;
}
