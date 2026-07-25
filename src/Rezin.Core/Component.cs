using Rezin.Core.Events;
using Rezin.Reflection;

namespace Rezin.Core;

/// <summary>
/// Base class for behavior attached to a <see cref="GameObject"/> (mirrors ezComponent).
/// Derived components should carry [Reflected] / [ReflectedProperty] to appear in RTTI.
/// </summary>
public abstract class Component : ReflectedObject
{
    public GameObject Owner { get; internal set; } = null!;
    public bool IsActive { get; set; } = true;

    protected internal virtual void OnActivate()
    {
    }

    protected internal virtual void OnDeactivate()
    {
    }

    /// <summary>General gameplay/logic tick, runs first each frame (mirrors ezEngine's Async update phase).</summary>
    protected internal virtual void Update(float deltaTime)
    {
    }

    /// <summary>
    /// Runs after every object's <see cref="Update"/> this frame - integrate forces/velocity
    /// into position here (e.g. RigidBody). Mirrors the "integrate" step of a physics tick.
    /// </summary>
    protected internal virtual void PhysicsUpdate(float deltaTime)
    {
    }

    /// <summary>
    /// Runs after every object's <see cref="PhysicsUpdate"/> this frame - detect/resolve
    /// collisions here, once every body has already moved for this frame (e.g. PhysicsSpace).
    /// </summary>
    protected internal virtual void PostPhysicsUpdate(float deltaTime)
    {
    }

    /// <summary>Subscribes to events dispatched on <see cref="Owner"/> (mirrors Zero.Connect(Owner, ...)).</summary>
    protected void Connect<TEvent>(Action<TEvent> handler) where TEvent : GameEvent => Owner.Connect(handler);

    protected void Disconnect<TEvent>(Action<TEvent> handler) where TEvent : GameEvent => Owner.Disconnect(handler);
}
