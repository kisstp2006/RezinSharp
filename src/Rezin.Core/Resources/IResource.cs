namespace Rezin.Core.Resources;

/// <summary>Marker for anything the <see cref="ResourceManager"/> can load and cache.</summary>
public interface IResource
{
    string Id { get; }
}
