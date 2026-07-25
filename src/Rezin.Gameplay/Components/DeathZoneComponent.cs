using Rezin.Core;
using Rezin.Physics.Events;
using Rezin.Reflection;

namespace Rezin.Gameplay.Components;

/// <summary>
/// A classic Zero Engine tutorial component: pair with a trigger collider, and anything
/// that touches it gets removed from the World.
/// </summary>
[Reflected(Category = "Gameplay")]
public sealed class DeathZoneComponent : Component
{
    protected override void OnActivate()
    {
        Connect<CollisionStartedEvent>(OnCollisionStarted);
    }

    private void OnCollisionStarted(CollisionStartedEvent gameEvent)
    {
        Owner.World?.DeleteObject(gameEvent.Other);
    }
}
