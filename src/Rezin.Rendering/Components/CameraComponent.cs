using System.Numerics;
using Rezin.Core;
using Rezin.Core.Components;
using Rezin.Foundation.Math;
using Rezin.Reflection;

namespace Rezin.Rendering.Components;

/// <summary>
/// A perspective camera that looks at a fixed world-space target from its owner's
/// position (mirrors ezCameraComponent, minus the full 6DOF free-look controller).
/// </summary>
[Reflected(Category = "Rendering")]
public sealed class CameraComponent : Component
{
    [ReflectedProperty]
    public Angle FieldOfView { get; set; } = Angle.FromDegrees(60f);

    [ReflectedProperty]
    public float NearPlane { get; set; } = 0.1f;

    [ReflectedProperty]
    public float FarPlane { get; set; } = 1000f;

    [ReflectedProperty]
    public Vector3 Target { get; set; } = Vector3.Zero;

    [ReflectedProperty]
    public Vector3 Up { get; set; } = Vector3.UnitY;

    public Matrix4x4 GetViewMatrix() => Matrix4x4.CreateLookAt(Owner.GetComponent<TransformComponent>()!.Position, Target, Up);

    public Matrix4x4 GetProjectionMatrix(float aspectRatio) =>
        Matrix4x4.CreatePerspectiveFieldOfView(FieldOfView.Radians, MathF.Max(aspectRatio, 0.0001f), NearPlane, FarPlane);
}
