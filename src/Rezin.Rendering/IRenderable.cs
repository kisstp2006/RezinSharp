using Rezin.Core;

namespace Rezin.Rendering;

/// <summary>
/// Implemented by any component that wants <see cref="SceneRenderer"/> to submit draw
/// calls for it. New renderer component types (UI widgets, particles, decals, ...) plug
/// straight into the pipeline just by implementing this — SceneRenderer itself never
/// needs to change, and every property here is plain and reflectable, so a future editor
/// can expose them in a property grid exactly like any other component data.
/// </summary>
public interface IRenderable
{
    /// <summary>Sort key; lower draws first. Use <see cref="RenderLayer"/> as anchors.</summary>
    int Layer { get; }

    /// <summary>Tie-breaker within the same <see cref="Layer"/>; lower draws first.</summary>
    int SortOrder { get; }

    bool IsActive { get; }

    /// <summary>
    /// Whether this draw should be depth-tested against everything already drawn this frame.
    /// Typically true for 3D world geometry and false for 2D/UI overlays, so overlays always
    /// paint on top regardless of what 3D content is behind them.
    /// </summary>
    bool UsesDepthTest { get; }

    void Submit(IGraphicsDevice device, GameObject owner);
}
