using System.Numerics;

namespace Rezin.Core;

/// <summary>Position/rotation/scale relative to a GameObject's parent (mirrors ezTransform).</summary>
public struct Transform
{
    public Vector3 Position;
    public Quaternion Rotation;
    public Vector3 Scale;

    public Transform(Vector3 position, Quaternion rotation, Vector3 scale)
    {
        Position = position;
        Rotation = rotation;
        Scale = scale;
    }

    public static Transform Identity => new(Vector3.Zero, Quaternion.Identity, Vector3.One);

    public readonly Matrix4x4 ToMatrix() =>
        Matrix4x4.CreateScale(Scale) *
        Matrix4x4.CreateFromQuaternion(Rotation) *
        Matrix4x4.CreateTranslation(Position);
}
