namespace Rezin.Foundation.Math;

/// <summary>
/// Strongly-typed angle, always stored internally as radians, to avoid the
/// degrees/radians mix-ups that plague raw float APIs (mirrors ezAngle).
/// </summary>
public readonly struct Angle : IEquatable<Angle>, IComparable<Angle>
{
    public float Radians { get; }
    public float Degrees => Radians * (180f / float.Pi);

    private Angle(float radians) => Radians = radians;

    public static Angle FromRadians(float radians) => new(radians);
    public static Angle FromDegrees(float degrees) => new(degrees * (float.Pi / 180f));

    public static readonly Angle Zero = new(0f);

    public static Angle operator +(Angle a, Angle b) => new(a.Radians + b.Radians);
    public static Angle operator -(Angle a, Angle b) => new(a.Radians - b.Radians);
    public static Angle operator -(Angle a) => new(-a.Radians);
    public static Angle operator *(Angle a, float scalar) => new(a.Radians * scalar);
    public static Angle operator /(Angle a, float scalar) => new(a.Radians / scalar);

    public static bool operator ==(Angle a, Angle b) => a.Radians.Equals(b.Radians);
    public static bool operator !=(Angle a, Angle b) => !a.Radians.Equals(b.Radians);

    public bool Equals(Angle other) => Radians.Equals(other.Radians);
    public override bool Equals(object? obj) => obj is Angle other && Equals(other);
    public override int GetHashCode() => Radians.GetHashCode();
    public int CompareTo(Angle other) => Radians.CompareTo(other.Radians);

    public override string ToString() => $"{Degrees:0.##}°";
}
