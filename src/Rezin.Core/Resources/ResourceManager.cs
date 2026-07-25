namespace Rezin.Core.Resources;

/// <summary>
/// Reference-counted resource cache with per-type loaders (mirrors ezResourceManager).
/// Loading is synchronous for now; an async streaming loader can slot in behind the
/// same <see cref="ResourceHandle{T}"/> API later without touching call sites.
/// </summary>
public static class ResourceManager
{
    private sealed class Entry
    {
        public required object Resource { get; init; }
        public int RefCount { get; set; }
    }

    private static readonly Dictionary<string, Entry> Cache = new();
    private static readonly Dictionary<Type, Func<string, object>> Loaders = new();

    public static void RegisterLoader<T>(Func<string, T> loader) where T : class, IResource =>
        Loaders[typeof(T)] = id => loader(id);

    public static ResourceHandle<T> Load<T>(string id) where T : class, IResource
    {
        if (Cache.TryGetValue(id, out var entry))
        {
            entry.RefCount++;
            return new ResourceHandle<T>(id);
        }

        if (!Loaders.TryGetValue(typeof(T), out var loader))
        {
            throw new InvalidOperationException($"No loader registered for resource type '{typeof(T).Name}'.");
        }

        Cache[id] = new Entry { Resource = loader(id), RefCount = 1 };
        return new ResourceHandle<T>(id);
    }

    public static T Resolve<T>(ResourceHandle<T> handle) where T : class, IResource
    {
        if (!Cache.TryGetValue(handle.Id, out var entry))
        {
            throw new InvalidOperationException($"Resource '{handle.Id}' is not loaded.");
        }

        return (T)entry.Resource;
    }

    public static void Release<T>(ResourceHandle<T> handle) where T : class, IResource
    {
        if (Cache.TryGetValue(handle.Id, out var entry) && --entry.RefCount <= 0)
        {
            Cache.Remove(handle.Id);
        }
    }
}
