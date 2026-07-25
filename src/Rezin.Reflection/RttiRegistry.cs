using System.Reflection;

namespace Rezin.Reflection;

/// <summary>
/// Central registry of reflected types, built by scanning assemblies for
/// <see cref="ReflectedAttribute"/> (mirrors ezRTTI's global type registry).
/// </summary>
public static class RttiRegistry
{
    private static readonly Dictionary<Type, RttiType> TypesByClr = new();
    private static readonly Dictionary<string, RttiType> TypesByName = new();

    public static IReadOnlyCollection<RttiType> AllTypes => TypesByClr.Values;

    public static RttiType? GetType(Type clrType) =>
        TypesByClr.TryGetValue(clrType, out var rtti) ? rtti : null;

    public static RttiType? GetType(string typeName) =>
        TypesByName.TryGetValue(typeName, out var rtti) ? rtti : null;

    public static RttiType GetOrRegisterType(Type clrType)
    {
        if (TypesByClr.TryGetValue(clrType, out var existing))
        {
            return existing;
        }

        var attribute = clrType.GetCustomAttribute<ReflectedAttribute>()
            ?? throw new ArgumentException($"Type '{clrType.FullName}' is not marked with [Reflected].", nameof(clrType));

        var properties = clrType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(p => (p, attr: p.GetCustomAttribute<ReflectedPropertyAttribute>()))
            .Where(t => t.attr is not null)
            .Select(t => new RttiProperty(t.p, t.attr!.DisplayName ?? t.p.Name))
            .ToArray();

        var ctor = clrType.GetConstructor(Type.EmptyTypes);
        Func<object>? allocator = ctor is not null ? () => ctor.Invoke(null) : null;

        var rttiType = new RttiType(clrType, attribute.Category, properties, allocator);

        // Register before resolving the parent so that self-referential/cyclic
        // scans during recursion can't register the same type twice.
        TypesByClr[clrType] = rttiType;
        TypesByName[rttiType.TypeName] = rttiType;

        if (clrType.BaseType is { } baseType && baseType.GetCustomAttribute<ReflectedAttribute>() is not null)
        {
            rttiType.ParentType = GetOrRegisterType(baseType);
        }

        return rttiType;
    }

    public static void RegisterAssembly(Assembly assembly)
    {
        foreach (var type in assembly.GetTypes())
        {
            if (type.GetCustomAttribute<ReflectedAttribute>() is not null)
            {
                GetOrRegisterType(type);
            }
        }
    }
}
