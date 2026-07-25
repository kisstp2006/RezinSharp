namespace Rezin.Rendering;

/// <summary>
/// Named anchors for the render-order sort key used by <see cref="IRenderable.Layer"/>.
/// Deliberately plain ints and not a closed enum, so games/tools can insert custom
/// layers between the built-in ones (e.g. "background" at World2D - 500) or add
/// entirely new ones above UI without touching this engine assembly.
/// </summary>
public static class RenderLayer
{
    public const int World3D = 0;
    public const int World2D = 1000;
    public const int UI = 2000;
}
