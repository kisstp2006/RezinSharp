using System.Numerics;
using Rezin.Core;
using Rezin.Core.Components;
using Rezin.Physics.Events;
using Rezin.Reflection;

namespace Rezin.Physics.Components;

/// <summary>
/// Coordinates the collision pass for its World (mirrors Zero's PhysicsSpace, typically
/// added once to a "Space" GameObject). Runs a brute-force O(n^2) AABB overlap check every
/// <see cref="PostPhysicsUpdate"/> - after every RigidBody has already integrated its motion
/// for the frame - dispatching Collision(Started|Ended)Event on both objects of every pair
/// that starts/stops overlapping, and pushing non-trigger pairs apart with a minimal
/// position-correction + velocity-zeroing response (no restitution/friction/rotation -
/// enough to stop bodies sinking into each other, not a full solver).
/// </summary>
[Reflected(Category = "Physics")]
public sealed class PhysicsSpaceComponent : Component
{
    public static readonly Vector3 DefaultGravity = new(0f, -9.81f, 0f);

    [ReflectedProperty]
    public Vector3 Gravity { get; set; } = DefaultGravity;

    private readonly HashSet<(ColliderComponent A, ColliderComponent B)> _touching = new();

    protected override void PostPhysicsUpdate(float deltaTime)
    {
        var world = Owner.World;
        if (world is null)
        {
            return;
        }

        var colliders = world.AllObjects
            .Select(go => go.GetComponent<ColliderComponent>())
            .Where(collider => collider is { IsActive: true })
            .Cast<ColliderComponent>()
            .ToArray();

        var currentlyTouching = new HashSet<(ColliderComponent A, ColliderComponent B)>();

        for (var i = 0; i < colliders.Length; i++)
        {
            for (var j = i + 1; j < colliders.Length; j++)
            {
                var a = colliders[i];
                var b = colliders[j];
                if (a.Owner == b.Owner || !Aabb.Overlaps(a.GetWorldAabb(), b.GetWorldAabb()))
                {
                    continue;
                }

                var pair = (a, b);
                currentlyTouching.Add(pair);

                if (!_touching.Contains(pair))
                {
                    a.Owner.Dispatch(new CollisionStartedEvent(b.Owner, b));
                    b.Owner.Dispatch(new CollisionStartedEvent(a.Owner, a));
                }

                if (!a.IsTrigger && !b.IsTrigger)
                {
                    ResolveCollision(a, b);
                }
            }
        }

        foreach (var pair in _touching)
        {
            if (!currentlyTouching.Contains(pair))
            {
                pair.A.Owner.Dispatch(new CollisionEndedEvent(pair.B.Owner, pair.B));
                pair.B.Owner.Dispatch(new CollisionEndedEvent(pair.A.Owner, pair.A));
            }
        }

        _touching.Clear();
        foreach (var pair in currentlyTouching)
        {
            _touching.Add(pair);
        }
    }

    private static void ResolveCollision(ColliderComponent a, ColliderComponent b)
    {
        var rigidBodyA = a.Owner.GetComponent<RigidBodyComponent>();
        var rigidBodyB = b.Owner.GetComponent<RigidBodyComponent>();
        var movableA = rigidBodyA is { BodyType: BodyType.Dynamic };
        var movableB = rigidBodyB is { BodyType: BodyType.Dynamic };

        if (!movableA && !movableB)
        {
            return;
        }

        var transformA = a.Owner.GetComponent<TransformComponent>();
        var transformB = b.Owner.GetComponent<TransformComponent>();
        if (transformA is null || transformB is null)
        {
            return;
        }

        var push = Aabb.ComputeMinimumTranslation(a.GetWorldAabb(), b.GetWorldAabb());

        if (movableA && movableB)
        {
            transformA.Position += push * 0.5f;
            transformB.Position -= push * 0.5f;
            ZeroVelocityAlong(rigidBodyA!, push);
            ZeroVelocityAlong(rigidBodyB!, push);
        }
        else if (movableA)
        {
            transformA.Position += push;
            ZeroVelocityAlong(rigidBodyA!, push);
        }
        else
        {
            transformB.Position -= push;
            ZeroVelocityAlong(rigidBodyB!, push);
        }
    }

    private static void ZeroVelocityAlong(RigidBodyComponent rigidBody, Vector3 axis)
    {
        var velocity = rigidBody.Velocity;
        if (axis.X != 0f)
        {
            velocity.X = 0f;
        }

        if (axis.Y != 0f)
        {
            velocity.Y = 0f;
        }

        if (axis.Z != 0f)
        {
            velocity.Z = 0f;
        }

        rigidBody.Velocity = velocity;
    }
}
