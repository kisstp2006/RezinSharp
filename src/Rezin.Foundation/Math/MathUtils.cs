using System.Numerics;

namespace Rezin.Foundation.Math;

public static class MathUtils
{
    public static float Clamp(float value, float min, float max) => System.Math.Clamp(value, min, max);
    public static float Saturate(float value) => System.Math.Clamp(value, 0f, 1f);

    public static float Lerp(float a, float b, float t) => a + (b - a) * t;

    public static Vector2 Lerp(Vector2 a, Vector2 b, float t) => Vector2.Lerp(a, b, t);
    public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => Vector3.Lerp(a, b, t);
    public static Quaternion Slerp(Quaternion a, Quaternion b, float t) => Quaternion.Slerp(a, b, t);

    public static bool IsNearlyEqual(float a, float b, float epsilon = 1e-6f) => System.Math.Abs(a - b) <= epsilon;

    public static Quaternion FromAxisAngle(Vector3 axis, Angle angle) =>
        Quaternion.CreateFromAxisAngle(Vector3.Normalize(axis), angle.Radians);

    public static Quaternion FromEulerAngles(Angle pitch, Angle yaw, Angle roll) =>
        Quaternion.CreateFromYawPitchRoll(yaw.Radians, pitch.Radians, roll.Radians);
}
