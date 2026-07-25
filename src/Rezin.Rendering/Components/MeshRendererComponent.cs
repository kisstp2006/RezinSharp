using System.Numerics;
using Rezin.Core;
using Rezin.Reflection;

namespace Rezin.Rendering.Components;

/// <summary>Draws its owning GameObject as a 3D mesh, lit by the device's fixed directional light.</summary>
[Reflected(Category = "Rendering")]
public sealed class MeshRendererComponent : Component, IRenderable
{
    [ReflectedProperty]
    public Vector4 Color { get; set; } = Vector4.One;

    [ReflectedProperty]
    public int Layer { get; set; } = RenderLayer.World3D;

    [ReflectedProperty]
    public int SortOrder { get; set; }

    [ReflectedProperty]
    public bool UsesDepthTest { get; set; } = true;

    /// <summary>GPU mesh handle; not reflected since it isn't editor-facing data.</summary>
    public IMesh? Mesh { get; set; }

    public void Submit(IGraphicsDevice device, GameObject owner)
    {
        if (Mesh is null)
        {
            return;
        }

        device.DrawMesh(Mesh, owner.GetWorldMatrix(), Color);
    }
}
