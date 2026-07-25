using System.Numerics;
using Rezin.Reflection;

namespace Rezin.Physics.Components;

[Reflected(Category = "Physics")]
public sealed class BoxColliderComponent : ColliderComponent
{
    [ReflectedProperty]
    public Vector3 Size { get; set; } = Vector3.One;

    public override Aabb GetWorldAabb()
    {
        var center = Owner.GetWorldMatrix().Translation + Offset;
        var half = Size / 2f;
        return new Aabb(center - half, center + half);
    }
}
