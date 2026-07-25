using System.Numerics;
using Rezin.Core;
using Rezin.Reflection;

namespace Rezin.Rendering.Components;

/// <summary>Draws its owning GameObject as a flat-colored, screen-space quad. Used for 2D content and, with <see cref="Layer"/> set to <see cref="RenderLayer.UI"/>, HUD elements.</summary>
[Reflected(Category = "Rendering")]
public sealed class QuadRendererComponent : Component, IRenderable
{
    [ReflectedProperty]
    public Vector4 Color { get; set; } = new(1f, 1f, 1f, 1f);

    [ReflectedProperty]
    public Vector2 Size { get; set; } = Vector2.One;

    [ReflectedProperty]
    public int Layer { get; set; } = RenderLayer.World2D;

    [ReflectedProperty]
    public int SortOrder { get; set; }

    [ReflectedProperty]
    public bool UsesDepthTest { get; set; } = false;

    public void Submit(IGraphicsDevice device, GameObject owner)
    {
        var sizeMatrix = Matrix4x4.CreateScale(Size.X, Size.Y, 1f);
        device.DrawQuad(sizeMatrix * owner.GetWorldMatrix(), Color);
    }
}
