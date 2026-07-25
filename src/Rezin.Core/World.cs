using Rezin.Core.Components;

namespace Rezin.Core;

/// <summary>
/// Owns a set of <see cref="GameObject"/>s and drives their per-frame component
/// update pass (mirrors ezWorld). One process can host several independent Worlds.
/// </summary>
public sealed class World
{
    private readonly List<GameObject> _rootObjects = new();
    private readonly List<GameObject> _allObjects = new();

    public string Name { get; }

    public World(string name)
    {
        Name = name;
    }

    public IReadOnlyList<GameObject> RootObjects => _rootObjects;
    public IReadOnlyList<GameObject> AllObjects => _allObjects;

    public GameObject CreateObject(string name)
    {
        var gameObject = new GameObject(name) { World = this };
        gameObject.AddComponent<TransformComponent>();
        _rootObjects.Add(gameObject);
        _allObjects.Add(gameObject);
        return gameObject;
    }

    public GameObject CreateObject(string name, GameObject parent)
    {
        var gameObject = new GameObject(name) { World = this };
        gameObject.AddComponent<TransformComponent>();
        parent.AddChild(gameObject);
        _allObjects.Add(gameObject);
        return gameObject;
    }

    public void DeleteObject(GameObject gameObject)
    {
        foreach (var child in gameObject.Children.ToArray())
        {
            DeleteObject(child);
        }

        gameObject.Parent?.RemoveChild(gameObject);
        _rootObjects.Remove(gameObject);
        _allObjects.Remove(gameObject);
    }

    /// <summary>First component whose type matches, searching every object in the world.</summary>
    public T? FindComponent<T>() where T : Component =>
        _allObjects.Select(go => go.GetComponent<T>()).FirstOrDefault(c => c is not null);

    /// <summary>
    /// Runs three passes over every active component - <see cref="Component.Update"/>
    /// (gameplay/logic), then <see cref="Component.PhysicsUpdate"/> (integrate motion),
    /// then <see cref="Component.PostPhysicsUpdate"/> (detect/resolve collisions against
    /// this frame's already-integrated positions) - mirroring ezEngine's multi-phase
    /// update. Every pass iterates a snapshot of the object list, not the live one - a
    /// component (e.g. a death-zone reacting to a collision event) may delete a GameObject
    /// mid-frame, which would otherwise mutate the list this method is iterating and throw.
    /// </summary>
    public void Update(float deltaTime)
    {
        var snapshot = _allObjects.ToArray();

        RunPass(snapshot, deltaTime, (component, dt) => component.Update(dt));
        RunPass(snapshot, deltaTime, (component, dt) => component.PhysicsUpdate(dt));
        RunPass(snapshot, deltaTime, (component, dt) => component.PostPhysicsUpdate(dt));
    }

    private static void RunPass(GameObject[] snapshot, float deltaTime, Action<Component, float> phase)
    {
        foreach (var gameObject in snapshot)
        {
            foreach (var component in gameObject.Components.ToArray())
            {
                if (component.IsActive)
                {
                    phase(component, deltaTime);
                }
            }
        }
    }
}
