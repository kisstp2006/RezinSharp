using System.Numerics;
using System.Reflection;
using Rezin.Core;
using Rezin.Core.Components;
using Rezin.Foundation.Logging;
using Rezin.Foundation.Math;
using Rezin.Foundation.Time;
using Rezin.Gameplay.Components;
using Rezin.Physics;
using Rezin.Physics.Components;
using Rezin.Physics.Events;
using Rezin.Reflection;
using Rezin.Rendering;
using Rezin.Rendering.Components;
using Rezin.Sandbox3D;

Log.AddWriter(new ConsoleLogWriter());
Log.Info("Sandbox3D", "RezinSharp 3D sandbox starting up...");

// --- RTTI: scan the assemblies that carry [Reflected] types and print what was found. ---
RttiRegistry.RegisterAssembly(typeof(TransformComponent).Assembly);    // Rezin.Core
RttiRegistry.RegisterAssembly(typeof(MeshRendererComponent).Assembly); // Rezin.Rendering
RttiRegistry.RegisterAssembly(typeof(RigidBodyComponent).Assembly);    // Rezin.Physics
RttiRegistry.RegisterAssembly(typeof(DeathZoneComponent).Assembly);    // Rezin.Gameplay
RttiRegistry.RegisterAssembly(Assembly.GetExecutingAssembly());        // Rezin.Sandbox3D

Log.Info("RTTI", $"{RttiRegistry.AllTypes.Count} reflected types registered:");
foreach (var type in RttiRegistry.AllTypes)
{
    var properties = string.Join(", ", type.AllProperties().Select(p => $"{p.PropertyType.Name} {p.Name}"));
    Log.Info("RTTI", $"  {type.TypeName} ({type.Category}) : {type.ParentType?.TypeName ?? "-"}  [{properties}]");
}

// --- World: a spinning pivot with a central cube and a smaller orbiting cube, seen through a camera. ---
var world = new World("Sandbox3DWorld");

var pivot = world.CreateObject("Pivot");
pivot.AddComponent<RotatorComponent>().DegreesPerSecond = Angle.FromDegrees(30f);

var centerCube = world.CreateObject("CenterCube", pivot);
centerCube.AddComponent<RotatorComponent>().DegreesPerSecond = Angle.FromDegrees(90f);
var centerRenderer = centerCube.AddComponent<MeshRendererComponent>();
centerRenderer.Color = new Vector4(0.9f, 0.3f, 0.2f, 1f);

var moon = world.CreateObject("Moon", pivot);
moon.GetComponent<TransformComponent>()!.Position = new Vector3(2.5f, 0f, 0f);
moon.GetComponent<TransformComponent>()!.Scale = new Vector3(0.4f);
var moonRenderer = moon.AddComponent<MeshRendererComponent>();
moonRenderer.Color = new Vector4(0.2f, 0.6f, 1f, 1f);

var cameraObject = world.CreateObject("MainCamera");
cameraObject.GetComponent<TransformComponent>()!.Position = new Vector3(0f, 3f, 6f);
cameraObject.AddComponent<CameraComponent>().Target = Vector3.Zero;

// A screen-space HUD crosshair: QuadRendererComponent always draws in orthographic screen
// space regardless of the 3D camera, and RenderLayer.UI + UsesDepthTest=false means
// SceneRenderer paints it after (and always on top of) the depth-tested 3D cubes above.
var hud = world.CreateObject("HudCrosshair");
var hudQuad = hud.AddComponent<QuadRendererComponent>();
hudQuad.Color = new Vector4(1f, 1f, 0f, 1f);
hudQuad.Size = new Vector2(16f, 16f);
hudQuad.Layer = RenderLayer.UI;

// --- Physics: a "Space" object coordinates the world's collision pass, a falling cube gets
// pulled down by RigidBody/gravity, and a DeathZone below it removes anything that touches it -
// the classic Zero Engine tutorial setup, translated to Rezin's component system. ---
var space = world.CreateObject("Space");
space.AddComponent<PhysicsSpaceComponent>();

var fallingCube = world.CreateObject("FallingCube");
fallingCube.GetComponent<TransformComponent>()!.Position = new Vector3(-2f, 4f, 0f);
var fallingCubeRenderer = fallingCube.AddComponent<MeshRendererComponent>();
fallingCubeRenderer.Color = new Vector4(0.4f, 0.9f, 0.3f, 1f);
fallingCube.AddComponent<RigidBodyComponent>();
fallingCube.AddComponent<BoxColliderComponent>();
fallingCube.Connect<CollisionStartedEvent>(evt => Log.Info("Physics", $"{fallingCube.Name} touched {evt.Other.Name}"));

var deathZone = world.CreateObject("DeathZone");
deathZone.GetComponent<TransformComponent>()!.Position = new Vector3(-2f, -1f, 0f);
deathZone.AddComponent<BoxColliderComponent>().Size = new Vector3(4f, 1f, 4f);
deathZone.GetComponent<BoxColliderComponent>()!.IsTrigger = true;
deathZone.AddComponent<DeathZoneComponent>();

Log.Info("World", $"World '{world.Name}' has {world.AllObjects.Count} objects.");

// --- Window + run loop. ---
using var window = new GameWindow("RezinSharp Sandbox3D", 1280, 720);

window.Load += () =>
{
    // One mesh, three instances - matches how a real engine would share GPU mesh data across GameObjects.
    var cubeMesh = window.GraphicsDevice.CreateMesh(PrimitiveMeshes.CreateCube());
    centerRenderer.Mesh = cubeMesh;
    moonRenderer.Mesh = cubeMesh;
    fallingCubeRenderer.Mesh = cubeMesh;
};

var clock = new Clock();

window.RenderFrame += _ =>
{
    clock.Tick();
    world.Update(clock.DeltaSeconds);

    window.GraphicsDevice.Clear(new Vector4(0.05f, 0.05f, 0.08f, 1f));
    SceneRenderer.Render(window.GraphicsDevice, world, window.AspectRatio);
};

window.Run();
