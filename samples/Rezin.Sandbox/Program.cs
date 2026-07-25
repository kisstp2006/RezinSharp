using System.Numerics;
using System.Reflection;
using Rezin.Core;
using Rezin.Core.Components;
using Rezin.Core.Events;
using Rezin.Core.Resources;
using Rezin.Foundation.Logging;
using Rezin.Foundation.Math;
using Rezin.Foundation.Time;
using Rezin.Reflection;
using Rezin.Rendering;
using Rezin.Rendering.Components;
using Rezin.Sandbox;

Log.AddWriter(new ConsoleLogWriter());
Log.Info("Sandbox", "RezinSharp starting up...");

// --- RTTI: scan the assemblies that carry [Reflected] types and print what was found. ---
RttiRegistry.RegisterAssembly(typeof(TransformComponent).Assembly);    // Rezin.Core
RttiRegistry.RegisterAssembly(typeof(QuadRendererComponent).Assembly); // Rezin.Rendering
RttiRegistry.RegisterAssembly(Assembly.GetExecutingAssembly());        // Rezin.Sandbox

Log.Info("RTTI", $"{RttiRegistry.AllTypes.Count} reflected types registered:");
foreach (var type in RttiRegistry.AllTypes)
{
    var properties = string.Join(", ", type.AllProperties().Select(p => $"{p.PropertyType.Name} {p.Name}"));
    Log.Info("RTTI", $"  {type.TypeName} ({type.Category}) : {type.ParentType?.TypeName ?? "-"}  [{properties}]");
}

// --- ResourceManager: load a trivial in-memory "material" resource. ---
ResourceManager.RegisterLoader<ColorMaterial>(id => new ColorMaterial(id, new Vector4(0.9f, 0.3f, 0.2f, 1f)));
var material = ResourceManager.Load<ColorMaterial>("materials/default_red").Resolve();
Log.Info("Resources", $"Loaded resource '{material.Id}' -> {material.Color}");

// --- World: a rotating parent quad with a smaller orbiting child quad. ---
var world = new World("SandboxWorld");

var rotor = world.CreateObject("Rotor");
rotor.AddComponent<RotatorComponent>().DegreesPerSecond = Angle.FromDegrees(60f);
rotor.AddComponent<QuadRendererComponent>().Color = material.Color;
rotor.GetComponent<QuadRendererComponent>()!.Size = new Vector2(150f, 150f);

var satellite = world.CreateObject("Satellite", rotor);
satellite.GetComponent<TransformComponent>()!.Position = new Vector3(120f, 0f, 0f);
var satelliteQuad = satellite.AddComponent<QuadRendererComponent>();
satelliteQuad.Color = new Vector4(0.2f, 0.6f, 1f, 1f);
satelliteQuad.Size = new Vector2(30f, 30f);

// --- Events: a LogicTimerComponent proves the Zero-style event system works without physics. ---
var timerObject = world.CreateObject("DemoTimer");
timerObject.AddComponent<LogicTimerComponent>().Duration = 2f;
timerObject.Connect<TimerCompletedEvent>(_ => Log.Info("Timer", "2 second timer fired!"));

Log.Info("World", $"World '{world.Name}' has {world.AllObjects.Count} objects.");

// --- Window + run loop. ---
using var window = new GameWindow("RezinSharp Sandbox", 1280, 720);
var clock = new Clock();

window.RenderFrame += _ =>
{
    clock.Tick();
    world.Update(clock.DeltaSeconds);

    window.GraphicsDevice.Clear(new Vector4(0.08f, 0.08f, 0.1f, 1f));
    SceneRenderer.Render(window.GraphicsDevice, world);
};

window.Run();
