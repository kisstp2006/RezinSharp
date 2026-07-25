using System.Numerics;

namespace Rezin.Rendering;

/// <summary>Hand-authored geometry for quick 3D prototyping (mirrors ezGeometry's box/sphere helpers).</summary>
public static class PrimitiveMeshes
{
    public static MeshData CreateCube(float size = 1f)
    {
        var h = size / 2f;

        (Vector3 Normal, Vector3[] Corners)[] faces =
        [
            (Vector3.UnitZ, [new Vector3(-h, -h, h), new Vector3(h, -h, h), new Vector3(h, h, h), new Vector3(-h, h, h)]),
            (-Vector3.UnitZ, [new Vector3(h, -h, -h), new Vector3(-h, -h, -h), new Vector3(-h, h, -h), new Vector3(h, h, -h)]),
            (Vector3.UnitX, [new Vector3(h, -h, h), new Vector3(h, -h, -h), new Vector3(h, h, -h), new Vector3(h, h, h)]),
            (-Vector3.UnitX, [new Vector3(-h, -h, -h), new Vector3(-h, -h, h), new Vector3(-h, h, h), new Vector3(-h, h, -h)]),
            (Vector3.UnitY, [new Vector3(-h, h, h), new Vector3(h, h, h), new Vector3(h, h, -h), new Vector3(-h, h, -h)]),
            (-Vector3.UnitY, [new Vector3(-h, -h, -h), new Vector3(h, -h, -h), new Vector3(h, -h, h), new Vector3(-h, -h, h)]),
        ];

        var vertices = new List<MeshVertex>(24);
        var indices = new List<uint>(36);

        foreach (var (normal, corners) in faces)
        {
            var baseIndex = (uint)vertices.Count;
            foreach (var corner in corners)
            {
                vertices.Add(new MeshVertex(corner, normal));
            }

            indices.AddRange([baseIndex, baseIndex + 1, baseIndex + 2, baseIndex + 2, baseIndex + 3, baseIndex]);
        }

        return new MeshData { Vertices = vertices.ToArray(), Indices = indices.ToArray() };
    }
}
