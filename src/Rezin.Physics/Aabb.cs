using System.Numerics;

namespace Rezin.Physics;

/// <summary>
/// World-space axis-aligned bounding box. Backs both the overlap test and a basic
/// push-out resolution - intentionally crude (no rotation/real contact manifold,
/// no restitution/friction), matching the "simple but functional" scope; a real
/// physics engine can slot in behind <see cref="Rezin.Physics.Components.ColliderComponent"/>
/// later without touching callers.
/// </summary>
public readonly record struct Aabb(Vector3 Min, Vector3 Max)
{
    public static bool Overlaps(Aabb a, Aabb b) =>
        a.Min.X <= b.Max.X && a.Max.X >= b.Min.X &&
        a.Min.Y <= b.Max.Y && a.Max.Y >= b.Min.Y &&
        a.Min.Z <= b.Max.Z && a.Max.Z >= b.Min.Z;

    /// <summary>
    /// The vector to add to <paramref name="a"/>'s position that pushes it fully out of
    /// <paramref name="b"/> along whichever single axis has the least overlap (the
    /// standard minimum-translation-vector approach for AABB resolution).
    /// </summary>
    public static Vector3 ComputeMinimumTranslation(Aabb a, Aabb b)
    {
        var overlapX = MathF.Min(a.Max.X, b.Max.X) - MathF.Max(a.Min.X, b.Min.X);
        var overlapY = MathF.Min(a.Max.Y, b.Max.Y) - MathF.Max(a.Min.Y, b.Min.Y);
        var overlapZ = MathF.Min(a.Max.Z, b.Max.Z) - MathF.Max(a.Min.Z, b.Min.Z);

        var centerA = (a.Min + a.Max) * 0.5f;
        var centerB = (b.Min + b.Max) * 0.5f;

        if (overlapX <= overlapY && overlapX <= overlapZ)
        {
            return new Vector3(centerA.X < centerB.X ? -overlapX : overlapX, 0f, 0f);
        }

        if (overlapY <= overlapX && overlapY <= overlapZ)
        {
            return new Vector3(0f, centerA.Y < centerB.Y ? -overlapY : overlapY, 0f);
        }

        return new Vector3(0f, 0f, centerA.Z < centerB.Z ? -overlapZ : overlapZ);
    }
}
