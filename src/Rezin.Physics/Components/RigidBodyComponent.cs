using System.Numerics;
using Rezin.Core;
using Rezin.Core.Components;
using Rezin.Reflection;

namespace Rezin.Physics.Components;

/// <summary>Simple velocity-based body (mirrors Zero's RigidBody, minus real collision resolution).</summary>
[Reflected(Category = "Physics")]
public sealed class RigidBodyComponent : Component
{
    [ReflectedProperty]
    public BodyType BodyType { get; set; } = BodyType.Dynamic;

    [ReflectedProperty]
    public Vector3 Velocity { get; set; } = Vector3.Zero;

    [ReflectedProperty]
    public float Mass { get; set; } = 1f;

    [ReflectedProperty]
    public bool UseGravity { get; set; } = true;

    protected override void PhysicsUpdate(float deltaTime)
    {
        if (BodyType != BodyType.Dynamic)
        {
            return;
        }

        var transform = Owner.GetComponent<TransformComponent>();
        if (transform is null)
        {
            return;
        }

        if (UseGravity)
        {
            var gravity = Owner.World?.FindComponent<PhysicsSpaceComponent>()?.Gravity ?? PhysicsSpaceComponent.DefaultGravity;
            Velocity += gravity * deltaTime;
        }

        transform.Position += Velocity * deltaTime;
    }
}
