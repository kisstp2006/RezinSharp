using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace Rezin.Rendering;

/// <summary>
/// Thin wrapper around Silk.NET's windowing/run-loop so the rest of Rezin never
/// has to reference Silk.NET types directly (mirrors ezWindow + the app's run loop).
/// </summary>
public sealed class GameWindow : IDisposable
{
    private readonly IWindow _window;
    private OpenGlGraphicsDevice? _graphicsDevice;

    public event Action? Load;
    public event Action<float>? UpdateFrame;
    public event Action<float>? RenderFrame;
    public event Action<int, int>? Resized;

    public IGraphicsDevice GraphicsDevice =>
        _graphicsDevice ?? throw new InvalidOperationException("The window has not finished loading yet.");

    public int Width { get; private set; }
    public int Height { get; private set; }
    public float AspectRatio => Height > 0 ? Width / (float)Height : 1f;

    public GameWindow(string title, int width, int height)
    {
        Width = width;
        Height = height;

        var options = WindowOptions.Default with
        {
            Title = title,
            Size = new Vector2D<int>(width, height),
        };

        _window = Window.Create(options);
        _window.Load += OnLoad;
        _window.Update += deltaSeconds => UpdateFrame?.Invoke((float)deltaSeconds);
        _window.Render += deltaSeconds => RenderFrame?.Invoke((float)deltaSeconds);
        _window.Resize += size =>
        {
            Width = size.X;
            Height = size.Y;
            _graphicsDevice?.SetViewport(size.X, size.Y);
            Resized?.Invoke(size.X, size.Y);
        };
    }

    private void OnLoad()
    {
        _graphicsDevice = new OpenGlGraphicsDevice(_window);
        Load?.Invoke();
    }

    public void Run() => _window.Run();

    public void Dispose() => _window.Dispose();
}
