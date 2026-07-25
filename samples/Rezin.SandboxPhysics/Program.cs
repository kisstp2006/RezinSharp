using System.Numerics;
using System.Reflection;
using Rezin.Core;
using Rezin.Core.Components;
using Rezin.Core.Events;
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

Log.AddWriter(new ConsoleLogWriter());
Log.Info("SandboxPhysics", "RezinSharp physics sandbox starting up...");

// --- RTTI: scan every assembly that carries [Reflected] types and print what was found. ---
RttiRegistry.RegisterAssembly(typeof(TransformComponent).Assembly);    // Rezin.Core
RttiRegistry.RegisterAssembly(typeof(MeshRendererComponent).Assembly); // Rezin.Rendering
RttiRegistry.RegisterAssembly(typeof(RigidBodyComponent).Assembly);    // Rezin.Physics
RttiRegistry.RegisterAssembly(typeof(DeathZoneComponent).Assembly);    // Rezin.Gameplay

Log.Info("RTTI", $"{RttiRegistry.AllTypes.Count} reflected types registered:");
foreach (var type in RttiRegistry.AllTypes)
{
    var properties = string.Join(", ", type.AllProperties().Select(p => $"{p.PropertyType.Name} {p.Name}"));
    Log.Info("RTTI", $"  {type.TypeName} ({type.Category}) : {type.ParentType?.TypeName ?? "-"}  [{properties}]");
}

// --- World: a PhysicsSpace, a visual (non-colliding) ground plane, a DeathZone below it,
// and a spawner that keeps dropping random Box/Sphere-collider cubes from above. This is
// the dedicated home for exercising every one of the 10 components together. ---
var world = new World("PhysicsSandboxWorld");

var space = world.CreateObject("Space");
space.AddComponent<PhysicsSpaceComponent>();

var cameraObject = world.CreateObject("MainCamera");
cameraObject.GetComponent<TransformComponent>()!.Position = new Vector3(0f, 5f, 14f);
cameraObject.AddComponent<CameraComponent>().Target = new Vector3(0f, 0f, 0f);

// A static platform: no RigidBodyComponent means PhysicsSpaceComponent's resolver treats
// it as immovable, so falling cubes get pushed back out and rest on top of it instead of
// sinking through. The collider Size is set to match the visual scale by hand, since
// BoxColliderComponent.Size is independent of TransformComponent.Scale.
var ground = world.CreateObject("Ground");
ground.GetComponent<TransformComponent>()!.Position = new Vector3(0f, -2.5f, 0f);
ground.GetComponent<TransformComponent>()!.Scale = new Vector3(10f, 0.3f, 10f);
var groundRenderer = ground.AddComponent<MeshRendererComponent>();
groundRenderer.Color = new Vector4(0.3f, 0.3f, 0.35f, 1f);
ground.AddComponent<BoxColliderComponent>().Size = new Vector3(10f, 0.3f, 10f);

var deathZone = world.CreateObject("DeathZone");
deathZone.GetComponent<TransformComponent>()!.Position = new Vector3(0f, -4f, 0f);
var deathZoneCollider = deathZone.AddComponent<BoxColliderComponent>();
deathZoneCollider.Size = new Vector3(12f, 1f, 12f);
deathZoneCollider.IsTrigger = true;
deathZone.AddComponent<DeathZoneComponent>();

// --- Spawner: LogicTimerComponent + RandomContextComponent drive a steady stream of falling
// cubes, alternating BoxCollider/SphereCollider so both collider shapes get exercised. ---
var spawner = world.CreateObject("Spawner");
var spawnerRandom = spawner.AddComponent<RandomContextComponent>();
var spawnerTimer = spawner.AddComponent<LogicTimerComponent>();
spawnerTimer.Duration = 1.2f;
spawnerTimer.Repeat = true;

IMesh? cubeMesh = null;
var spawnCount = 0;

void SpawnFallingCube()
{
    spawnCount++;
    var cube = world.CreateObject($"FallingCube{spawnCount}");
    cube.GetComponent<TransformComponent>()!.Position = new Vector3(spawnerRandom.Range(-4f, 4f), 8f, 0f);

    var renderer = cube.AddComponent<MeshRendererComponent>();
    renderer.Color = new Vector4(spawnerRandom.Range(0.3f, 1f), spawnerRandom.Range(0.3f, 1f), spawnerRandom.Range(0.3f, 1f), 1f);
    renderer.Mesh = cubeMesh;

    var rigidBody = cube.AddComponent<RigidBodyComponent>();
    rigidBody.Velocity = new Vector3(spawnerRandom.Range(-1f, 1f), 0f, spawnerRandom.Range(-1f, 1f));

    if (spawnCount % 2 == 0)
    {
        cube.AddComponent<SphereColliderComponent>();
    }
    else
    {
        cube.AddComponent<BoxColliderComponent>();
    }

    cube.Connect<CollisionStartedEvent>(evt => Log.Info("Physics", $"{cube.Name} touched {evt.Other.Name}"));
}

spawner.Connect<TimerCompletedEvent>(_ => SpawnFallingCube());

Log.Info("World", $"World '{world.Name}' has {world.AllObjects.Count} objects.");

// --- Window + run loop. ---
using var window = new GameWindow("RezinSharp Physics Sandbox", 1280, 720);

window.Load += () =>
{
    cubeMesh = window.GraphicsDevice.CreateMesh(PrimitiveMeshes.CreateCube());
    groundRenderer.Mesh = cubeMesh;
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
