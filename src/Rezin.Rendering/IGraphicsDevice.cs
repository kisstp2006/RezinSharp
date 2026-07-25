using System.Numerics;

namespace Rezin.Rendering;

/// <summary>
/// Backend-agnostic drawing surface (mirrors ezGALDevice/ezRenderContext at a much smaller
/// scale). Only OpenGL is implemented today; Vulkan/D3D11 backends can implement this
/// same interface later without touching Core or GameEngine code.
/// </summary>
public interface IGraphicsDevice
{
    void Clear(Vector4 color);
    void SetViewport(int width, int height);

    /// <summary>Toggles depth testing/writing for subsequent draws (see <see cref="IRenderable.UsesDepthTest"/>).</summary>
    void SetDepthTestEnabled(bool enabled);

    /// <summary>Draws a screen-space, orthographic quad (the 2D pipeline).</summary>
    void DrawQuad(Matrix4x4 worldMatrix, Vector4 color);

    /// <summary>Sets the view/projection used by subsequent <see cref="DrawMesh"/> calls (the 3D pipeline).</summary>
    void SetCamera(Matrix4x4 view, Matrix4x4 projection);

    IMesh CreateMesh(MeshData data);

    void DrawMesh(IMesh mesh, Matrix4x4 worldMatrix, Vector4 color);
}
