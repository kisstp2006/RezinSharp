using System.Numerics;
using Rezin.Core;
using Rezin.Reflection;

namespace Rezin.Physics.Components;

/// <summary>Shared data/contract for collision shapes (mirrors Zero's abstract Collider base).</summary>
[Reflected(Category = "Physics")]
public abstract class ColliderComponent : Component
{
    [ReflectedProperty]
    public bool IsTrigger { get; set; }

    [ReflectedProperty]
    public Vector3 Offset { get; set; } = Vector3.Zero;

    public abstract Aabb GetWorldAabb();
}
