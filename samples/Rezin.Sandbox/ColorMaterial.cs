using System.Numerics;
using Rezin.Core.Resources;

namespace Rezin.Sandbox;

/// <summary>Trivial sample resource: just a name and a color, to exercise ResourceManager.</summary>
public sealed class ColorMaterial : IResource
{
    public string Id { get; }
    public Vector4 Color { get; }

    public ColorMaterial(string id, Vector4 color)
    {
        Id = id;
        Color = color;
    }
}
