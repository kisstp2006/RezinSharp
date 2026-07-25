using System.Diagnostics;

namespace Rezin.Foundation.Time;

/// <summary>
/// Tracks frame delta time and total elapsed time for a single update loop (mirrors ezClock).
/// </summary>
public sealed class Clock
{
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private long _lastTicks;

    public float DeltaSeconds { get; private set; }
    public double TotalSeconds { get; private set; }

    public void Tick()
    {
        var nowTicks = _stopwatch.ElapsedTicks;
        var deltaTicks = nowTicks - _lastTicks;
        _lastTicks = nowTicks;

        DeltaSeconds = (float)(deltaTicks / (double)Stopwatch.Frequency);
        TotalSeconds += DeltaSeconds;
    }
}
