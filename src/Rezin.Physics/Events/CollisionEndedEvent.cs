using Rezin.Core;
using Rezin.Core.Events;
using Rezin.Physics.Components;

namespace Rezin.Physics.Events;

/// <summary>Dispatched on both involved GameObjects the frame their colliders stop overlapping.</summary>
public sealed class CollisionEndedEvent(GameObject other, ColliderComponent otherCollider) : GameEvent
{
    public GameObject Other { get; } = other;
    public ColliderComponent OtherCollider { get; } = otherCollider;
}
