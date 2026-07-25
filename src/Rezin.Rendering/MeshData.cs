namespace Rezin.Rendering;

/// <summary>CPU-side mesh description, uploaded once via <see cref="IGraphicsDevice.CreateMesh"/>.</summary>
public sealed class MeshData
{
    public required MeshVertex[] Vertices { get; init; }
    public required uint[] Indices { get; init; }
}
