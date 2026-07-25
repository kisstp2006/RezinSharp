using System.Reflection;

namespace Rezin.Reflection;

/// <summary>
/// Reflected view of a single property, with cached delegate-based access
/// (avoids repeated <see cref="PropertyInfo"/> reflection on the hot path).
/// </summary>
public sealed class RttiProperty
{
    public string Name { get; }
    public Type PropertyType { get; }
    public bool IsReadOnly { get; }

    private readonly Func<object, object?> _getter;
    private readonly Action<object, object?>? _setter;

    internal RttiProperty(PropertyInfo propertyInfo, string name)
    {
        Name = name;
        PropertyType = propertyInfo.PropertyType;
        IsReadOnly = !propertyInfo.CanWrite;

        _getter = instance => propertyInfo.GetValue(instance);
        _setter = propertyInfo.CanWrite
            ? (instance, value) => propertyInfo.SetValue(instance, value)
            : null;
    }

    public object? GetValue(object instance) => _getter(instance);

    public void SetValue(object instance, object? value)
    {
        if (_setter is null)
        {
            throw new InvalidOperationException($"Property '{Name}' is read-only.");
        }

        _setter(instance, value);
    }
}
