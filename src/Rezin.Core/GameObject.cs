using System.Numerics;
using Rezin.Core.Components;
using Rezin.Core.Events;

namespace Rezin.Core;

/// <summary>
/// A node in the scene graph: an optional parent/children hierarchy and a bag of
/// <see cref="Component"/>s that supply behavior and data - including its own
/// spatial placement, via <see cref="TransformComponent"/> (mirrors ezGameObject's
/// composition model, but Zero Engine's Cog in that Transform is a Component too,
/// not a built-in field).
/// </summary>
public sealed class GameObject
{
    private readonly List<GameObject> _children = new();
    private readonly List<Component> _components = new();
    private readonly Dictionary<Type, List<Delegate>> _eventHandlers = new();

    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; }
    public GameObject? Parent { get; private set; }
    public World? World { get; internal set; }

    public IReadOnlyList<GameObject> Children => _children;
    public IReadOnlyList<Component> Components => _components;

    public GameObject(string name)
    {
        Name = name;
    }

    public T AddComponent<T>() where T : Component, new()
    {
        var component = new T();
        AddComponent(component);
        return component;
    }

    public void AddComponent(Component component)
    {
        component.Owner = this;
        _components.Add(component);
        component.OnActivate();
    }

    public bool RemoveComponent(Component component)
    {
        if (!_components.Remove(component))
        {
            return false;
        }

        component.OnDeactivate();
        return true;
    }

    public T? GetComponent<T>() where T : Component => _components.OfType<T>().FirstOrDefault();

    public IEnumerable<T> GetComponents<T>() where T : Component => _components.OfType<T>();

    public void AddChild(GameObject child)
    {
        child.Parent?._children.Remove(child);
        child.Parent = this;
        _children.Add(child);
    }

    public void RemoveChild(GameObject child)
    {
        if (_children.Remove(child))
        {
            child.Parent = null;
        }
    }

    /// <summary>
    /// Convenience wrapper around <see cref="TransformComponent.GetWorldMatrix"/> so
    /// renderers/physics don't have to fetch the component themselves. Throws if this
    /// object has no TransformComponent - every object created via World has one by
    /// default, so this only fires if it was explicitly removed.
    /// </summary>
    public Matrix4x4 GetWorldMatrix()
    {
        var transform = GetComponent<TransformComponent>();
        if (transform is null)
        {
            throw new InvalidOperationException($"GameObject '{Name}' has no TransformComponent.");
        }

        return transform.GetWorldMatrix();
    }

    public void Connect<TEvent>(Action<TEvent> handler) where TEvent : GameEvent
    {
        if (!_eventHandlers.TryGetValue(typeof(TEvent), out var handlers))
        {
            handlers = new List<Delegate>();
            _eventHandlers[typeof(TEvent)] = handlers;
        }

        handlers.Add(handler);
    }

    public void Disconnect<TEvent>(Action<TEvent> handler) where TEvent : GameEvent
    {
        if (_eventHandlers.TryGetValue(typeof(TEvent), out var handlers))
        {
            handlers.Remove(handler);
        }
    }

    public void Dispatch<TEvent>(TEvent gameEvent) where TEvent : GameEvent
    {
        if (!_eventHandlers.TryGetValue(typeof(TEvent), out var handlers))
        {
            return;
        }

        foreach (var handler in handlers.Cast<Action<TEvent>>().ToArray())
        {
            handler(gameEvent);
        }
    }
}
