using System.Numerics;
using Rezin.Reflection;

namespace Rezin.Core.Components;

/// <summary>
/// A 2D size+origin rectangle, decoupled from any renderer or physics system (mirrors
/// Zero Engine's Area). Other components - 2D sprites, UI, trigger volumes - can read
/// this for sizing without depending on each other.
/// </summary>
[Reflected(Category = "Core")]
public sealed class AreaComponent : Component
{
    [ReflectedProperty]
    public Vector2 Size { get; set; } = Vector2.One;

    [ReflectedProperty]
    public Vector2 Origin { get; set; } = Vector2.Zero;

    public (Vector2 Min, Vector2 Max) GetLocalBounds()
    {
        var half = Size / 2f;
        return (Origin - half, Origin + half);
    }
}
