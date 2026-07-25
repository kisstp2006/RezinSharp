using Rezin.Reflection;

namespace Rezin.Core.Components;

/// <summary>
/// Seeded, per-object randomness that sibling components can read via
/// <c>Owner.GetComponent&lt;RandomContextComponent&gt;()</c> (mirrors Zero's RandomContext).
/// </summary>
[Reflected(Category = "Core")]
public sealed class RandomContextComponent : Component
{
    [ReflectedProperty]
    public int Seed { get; set; } = Environment.TickCount;

    private Random? _random;
    private Random RandomInstance => _random ??= new Random(Seed);

    public float Range(float min, float max) => min + (float)RandomInstance.NextDouble() * (max - min);

    public int RangeInclusive(int min, int max) => RandomInstance.Next(min, max + 1);
}
