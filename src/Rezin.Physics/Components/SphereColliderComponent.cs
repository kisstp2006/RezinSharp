using System.Numerics;
using Rezin.Reflection;

namespace Rezin.Physics.Components;

[Reflected(Category = "Physics")]
public sealed class SphereColliderComponent : ColliderComponent
{
    [ReflectedProperty]
    public float Radius { get; set; } = 0.5f;

    public override Aabb GetWorldAabb()
    {
        var center = Owner.GetWorldMatrix().Translation + Offset;
        var extent = new Vector3(Radius);
        return new Aabb(center - extent, center + extent);
    }
}
