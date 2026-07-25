using System.Numerics;
using Rezin.Core;
using Rezin.Core.Components;
using Rezin.Reflection;

namespace Rezin.Gameplay.Components;

/// <summary>Copies a target GameObject's world transform (plus an offset) onto its own every frame (mirrors Zero's ObjectLink).</summary>
[Reflected(Category = "Gameplay")]
public sealed class ObjectLinkComponent : Component
{
    public GameObject? Target { get; set; }

    [ReflectedProperty]
    public Vector3 Offset { get; set; } = Vector3.Zero;

    protected override void Update(float deltaTime)
    {
        if (Target is null)
        {
            return;
        }

        var targetTransform = Target.GetComponent<TransformComponent>();
        var ownTransform = Owner.GetComponent<TransformComponent>();
        if (targetTransform is null || ownTransform is null)
        {
            return;
        }

        Matrix4x4.Decompose(targetTransform.GetWorldMatrix(), out _, out var rotation, out var position);
        ownTransform.Position = position + Offset;
        ownTransform.Rotation = rotation;
    }
}
