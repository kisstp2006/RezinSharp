namespace Rezin.Core.Resources;

/// <summary>
/// Lightweight, copyable reference to a cached resource (mirrors ezTypedResourceHandle&lt;T&gt;).
/// The actual instance lives in <see cref="ResourceManager"/>; resolve it with <see cref="Resolve"/>.
/// </summary>
public readonly struct ResourceHandle<T> : IEquatable<ResourceHandle<T>> where T : class, IResource
{
    public string Id { get; }
    public bool IsValid => !string.IsNullOrEmpty(Id);

    internal ResourceHandle(string id) => Id = id;

    public T Resolve() => ResourceManager.Resolve(this);

    public void Release() => ResourceManager.Release(this);

    public bool Equals(ResourceHandle<T> other) => Id == other.Id;
    public override bool Equals(object? obj) => obj is ResourceHandle<T> other && Equals(other);
    public override int GetHashCode() => Id.GetHashCode();
}
