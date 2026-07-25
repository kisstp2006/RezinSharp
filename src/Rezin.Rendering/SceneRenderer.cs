using Rezin.Core;
using Rezin.Rendering.Components;

namespace Rezin.Rendering;

/// <summary>
/// Walks a World's GameObjects and submits every <see cref="IRenderable"/> component
/// it finds, in <see cref="IRenderable.Layer"/>/<see cref="IRenderable.SortOrder"/> order.
/// Depth testing is toggled per draw off of <see cref="IRenderable.UsesDepthTest"/>, so a
/// typical scene naturally layers as 3D world (depth-tested) -&gt; 2D world/sprites -&gt; UI
/// (both undepth-tested, always painted on top) without SceneRenderer knowing anything
/// about those categories itself - it only ever talks to the interface.
/// </summary>
public static class SceneRenderer
{
    /// <param name="aspectRatio">Only used when the world has an active <see cref="CameraComponent"/> (3D scenes).</param>
    public static void Render(IGraphicsDevice device, World world, float aspectRatio = 16f / 9f)
    {
        var camera = FindActiveCamera(world);
        if (camera is not null)
        {
            device.SetCamera(camera.GetViewMatrix(), camera.GetProjectionMatrix(aspectRatio));
        }

        var drawOrder = world.AllObjects
            .SelectMany(gameObject => gameObject.Components
                .OfType<IRenderable>()
                .Select(renderable => (Owner: gameObject, Renderable: renderable)))
            .Where(entry => entry.Renderable.IsActive)
            .OrderBy(entry => entry.Renderable.Layer)
            .ThenBy(entry => entry.Renderable.SortOrder);

        var depthTestEnabled = true;
        device.SetDepthTestEnabled(depthTestEnabled);

        foreach (var (owner, renderable) in drawOrder)
        {
            if (renderable.UsesDepthTest != depthTestEnabled)
            {
                depthTestEnabled = renderable.UsesDepthTest;
                device.SetDepthTestEnabled(depthTestEnabled);
            }

            renderable.Submit(device, owner);
        }
    }

    private static CameraComponent? FindActiveCamera(World world) =>
        world.AllObjects
            .Select(go => go.GetComponent<CameraComponent>())
            .FirstOrDefault(camera => camera is { IsActive: true });
}
