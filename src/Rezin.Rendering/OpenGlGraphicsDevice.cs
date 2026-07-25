using System.Numerics;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace Rezin.Rendering;

/// <summary>
/// Minimal OpenGL 3.3 core backend with two small pipelines: a screen-space
/// orthographic quad pipeline (2D) and a depth-tested, per-vertex-lit mesh
/// pipeline (3D). Batching/instancing can be layered on top of the same
/// <see cref="IGraphicsDevice"/> API later without touching Core/GameEngine code.
/// </summary>
internal sealed unsafe class OpenGlGraphicsDevice : IGraphicsDevice
{
    private const string QuadVertexSource = """
        #version 330 core
        layout (location = 0) in vec2 aPos;
        uniform mat4 uMvp;
        void main()
        {
            gl_Position = uMvp * vec4(aPos, 0.0, 1.0);
        }
        """;

    private const string QuadFragmentSource = """
        #version 330 core
        out vec4 FragColor;
        uniform vec4 uColor;
        void main()
        {
            FragColor = uColor;
        }
        """;

    private const string MeshVertexSource = """
        #version 330 core
        layout (location = 0) in vec3 aPos;
        layout (location = 1) in vec3 aNormal;
        uniform mat4 uModel;
        uniform mat4 uViewProj;
        out vec3 vNormal;
        void main()
        {
            vNormal = mat3(uModel) * aNormal;
            gl_Position = uViewProj * uModel * vec4(aPos, 1.0);
        }
        """;

    private const string MeshFragmentSource = """
        #version 330 core
        in vec3 vNormal;
        out vec4 FragColor;
        uniform vec4 uColor;
        void main()
        {
            vec3 n = normalize(vNormal);
            vec3 lightDir = normalize(vec3(0.5, 1.0, 0.3));
            float diffuse = max(dot(n, lightDir), 0.0);
            float lighting = 0.25 + diffuse * 0.75;
            FragColor = vec4(uColor.rgb * lighting, uColor.a);
        }
        """;

    private readonly GL _gl;

    private readonly uint _quadVao;
    private readonly uint _quadShaderProgram;
    private readonly int _quadUMvpLocation;
    private readonly int _quadUColorLocation;
    private Matrix4x4 _orthoProjection = Matrix4x4.Identity;

    private readonly uint _meshShaderProgram;
    private readonly int _meshUModelLocation;
    private readonly int _meshUViewProjLocation;
    private readonly int _meshUColorLocation;
    private Matrix4x4 _viewProjection = Matrix4x4.Identity;

    public OpenGlGraphicsDevice(IWindow window)
    {
        _gl = window.CreateOpenGL();

        _gl.Enable(EnableCap.DepthTest);
        _gl.DepthFunc(DepthFunction.Lequal);

        (_quadVao, _quadShaderProgram, _quadUMvpLocation, _quadUColorLocation) = CreateQuadPipeline();
        (_meshShaderProgram, _meshUModelLocation, _meshUViewProjLocation, _meshUColorLocation) = CreateMeshPipeline();

        SetViewport(window.Size.X, window.Size.Y);
    }

    private (uint vao, uint program, int uMvp, int uColor) CreateQuadPipeline()
    {
        float[] vertices = [-0.5f, -0.5f, 0.5f, -0.5f, 0.5f, 0.5f, -0.5f, 0.5f];
        uint[] indices = [0, 1, 2, 2, 3, 0];

        var vao = _gl.GenVertexArray();
        _gl.BindVertexArray(vao);

        var vbo = _gl.GenBuffer();
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        fixed (float* v = vertices)
        {
            _gl.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(vertices.Length * sizeof(float)), v, BufferUsageARB.StaticDraw);
        }

        var ebo = _gl.GenBuffer();
        _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);
        fixed (uint* idx = indices)
        {
            _gl.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)(indices.Length * sizeof(uint)), idx, BufferUsageARB.StaticDraw);
        }

        _gl.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), null);
        _gl.EnableVertexAttribArray(0);

        var program = CreateShaderProgram(QuadVertexSource, QuadFragmentSource);
        var uMvp = _gl.GetUniformLocation(program, "uMvp");
        var uColor = _gl.GetUniformLocation(program, "uColor");
        return (vao, program, uMvp, uColor);
    }

    private (uint program, int uModel, int uViewProj, int uColor) CreateMeshPipeline()
    {
        var program = CreateShaderProgram(MeshVertexSource, MeshFragmentSource);
        var uModel = _gl.GetUniformLocation(program, "uModel");
        var uViewProj = _gl.GetUniformLocation(program, "uViewProj");
        var uColor = _gl.GetUniformLocation(program, "uColor");
        return (program, uModel, uViewProj, uColor);
    }

    private uint CreateShaderProgram(string vertexSource, string fragmentSource)
    {
        var vertexShader = CompileShader(ShaderType.VertexShader, vertexSource);
        var fragmentShader = CompileShader(ShaderType.FragmentShader, fragmentSource);

        var program = _gl.CreateProgram();
        _gl.AttachShader(program, vertexShader);
        _gl.AttachShader(program, fragmentShader);
        _gl.LinkProgram(program);

        _gl.GetProgram(program, ProgramPropertyARB.LinkStatus, out var status);
        if (status == 0)
        {
            throw new InvalidOperationException($"Shader program link failed: {_gl.GetProgramInfoLog(program)}");
        }

        _gl.DetachShader(program, vertexShader);
        _gl.DetachShader(program, fragmentShader);
        _gl.DeleteShader(vertexShader);
        _gl.DeleteShader(fragmentShader);
        return program;
    }

    private uint CompileShader(ShaderType type, string source)
    {
        var shader = _gl.CreateShader(type);
        _gl.ShaderSource(shader, source);
        _gl.CompileShader(shader);

        _gl.GetShader(shader, ShaderParameterName.CompileStatus, out var status);
        if (status == 0)
        {
            throw new InvalidOperationException($"Shader compile failed ({type}): {_gl.GetShaderInfoLog(shader)}");
        }

        return shader;
    }

    public void SetViewport(int width, int height)
    {
        _gl.Viewport(0, 0, (uint)width, (uint)height);

        var halfWidth = MathF.Max(width, 1) / 2f;
        var halfHeight = MathF.Max(height, 1) / 2f;
        _orthoProjection = Matrix4x4.CreateOrthographicOffCenter(-halfWidth, halfWidth, -halfHeight, halfHeight, -1f, 1f);
    }

    public void Clear(Vector4 color)
    {
        _gl.ClearColor(color.X, color.Y, color.Z, color.W);
        _gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    }

    public void SetDepthTestEnabled(bool enabled)
    {
        if (enabled)
        {
            _gl.Enable(EnableCap.DepthTest);
        }
        else
        {
            _gl.Disable(EnableCap.DepthTest);
        }
    }

    public void DrawQuad(Matrix4x4 worldMatrix, Vector4 color)
    {
        _gl.UseProgram(_quadShaderProgram);
        _gl.BindVertexArray(_quadVao);

        var mvp = worldMatrix * _orthoProjection;
        UploadMatrix(_quadUMvpLocation, mvp);

        _gl.Uniform4(_quadUColorLocation, color.X, color.Y, color.Z, color.W);
        _gl.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, null);
    }

    public void SetCamera(Matrix4x4 view, Matrix4x4 projection) => _viewProjection = view * projection;

    public IMesh CreateMesh(MeshData data)
    {
        var vao = _gl.GenVertexArray();
        _gl.BindVertexArray(vao);

        Span<float> vertexData = stackalloc float[data.Vertices.Length * 6];
        for (var i = 0; i < data.Vertices.Length; i++)
        {
            var vertex = data.Vertices[i];
            var offset = i * 6;
            vertexData[offset + 0] = vertex.Position.X;
            vertexData[offset + 1] = vertex.Position.Y;
            vertexData[offset + 2] = vertex.Position.Z;
            vertexData[offset + 3] = vertex.Normal.X;
            vertexData[offset + 4] = vertex.Normal.Y;
            vertexData[offset + 5] = vertex.Normal.Z;
        }

        var vbo = _gl.GenBuffer();
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        fixed (float* v = vertexData)
        {
            _gl.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(vertexData.Length * sizeof(float)), v, BufferUsageARB.StaticDraw);
        }

        var ebo = _gl.GenBuffer();
        _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);
        fixed (uint* idx = data.Indices)
        {
            _gl.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)(data.Indices.Length * sizeof(uint)), idx, BufferUsageARB.StaticDraw);
        }

        const uint stride = 6 * sizeof(float);
        _gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, null);
        _gl.EnableVertexAttribArray(0);
        _gl.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, (void*)(3 * sizeof(float)));
        _gl.EnableVertexAttribArray(1);

        return new GlMesh(vao, (uint)data.Indices.Length);
    }

    public void DrawMesh(IMesh mesh, Matrix4x4 worldMatrix, Vector4 color)
    {
        if (mesh is not GlMesh glMesh)
        {
            throw new ArgumentException("Mesh was not created by this graphics device.", nameof(mesh));
        }

        _gl.UseProgram(_meshShaderProgram);
        _gl.BindVertexArray(glMesh.Vao);

        UploadMatrix(_meshUModelLocation, worldMatrix);
        UploadMatrix(_meshUViewProjLocation, _viewProjection);
        _gl.Uniform4(_meshUColorLocation, color.X, color.Y, color.Z, color.W);

        _gl.DrawElements(PrimitiveType.Triangles, glMesh.IndexCount, DrawElementsType.UnsignedInt, null);
    }

    private void UploadMatrix(int location, Matrix4x4 matrix)
    {
        Span<float> values =
        [
            matrix.M11, matrix.M12, matrix.M13, matrix.M14,
            matrix.M21, matrix.M22, matrix.M23, matrix.M24,
            matrix.M31, matrix.M32, matrix.M33, matrix.M34,
            matrix.M41, matrix.M42, matrix.M43, matrix.M44,
        ];

        fixed (float* ptr = values)
        {
            _gl.UniformMatrix4(location, 1, false, ptr);
        }
    }

    private sealed class GlMesh(uint vao, uint indexCount) : IMesh
    {
        public uint Vao { get; } = vao;
        public uint IndexCount { get; } = indexCount;
    }
}
