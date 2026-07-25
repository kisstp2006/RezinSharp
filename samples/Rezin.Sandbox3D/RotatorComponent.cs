using System.Numerics;
using Rezin.Core;
using Rezin.Core.Components;
using Rezin.Foundation.Math;
using Rezin.Reflection;

namespace Rezin.Sandbox3D;

/// <summary>Sample gameplay component: spins its owner around Y at a constant rate.</summary>
[Reflected(Category = "Gameplay")]
public sealed class RotatorComponent : Component
{
    [ReflectedProperty]
    public Angle DegreesPerSecond { get; set; } = Angle.FromDegrees(45f);

    protected override void Update(float deltaTime)
    {
        var transform = Owner.GetComponent<TransformComponent>();
        if (transform is null)
        {
            return;
        }

        var delta = Quaternion.CreateFromAxisAngle(Vector3.UnitY, DegreesPerSecond.Radians * deltaTime);
        transform.Rotation = Quaternion.Normalize(transform.Rotation * delta);
    }
}
