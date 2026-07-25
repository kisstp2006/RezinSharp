using System.Numerics;
using Rezin.Reflection;

namespace Rezin.Core.Components;

/// <summary>
/// Position/rotation/scale, added explicitly like any other component (mirrors Zero
/// Engine's Transform component - unlike ezEngine, where it's baked into ezGameObject).
/// <see cref="World.CreateObject(string)"/> adds one by default, matching how Zero's
/// "Empty" archetype always ships with a Transform.
/// </summary>
[Reflected(Category = "Core")]
public sealed class TransformComponent : Component
{
    [ReflectedProperty]
    public Vector3 Position { get; set; } = Vector3.Zero;

    [ReflectedProperty]
    public Quaternion Rotation { get; set; } = Quaternion.Identity;

    [ReflectedProperty]
    public Vector3 Scale { get; set; } = Vector3.One;

    public Matrix4x4 GetLocalMatrix() => new Transform(Position, Rotation, Scale).ToMatrix();

    /// <summary>Walks up the parent chain, composing local matrices into a full world transform.</summary>
    public Matrix4x4 GetWorldMatrix()
    {
        var local = GetLocalMatrix();
        var parentTransform = Owner.Parent?.GetComponent<TransformComponent>();
        return parentTransform is null ? local : local * parentTransform.GetWorldMatrix();
    }
}
