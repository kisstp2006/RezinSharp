using Rezin.Core.Events;
using Rezin.Reflection;

namespace Rezin.Core.Components;

/// <summary>Counts down and dispatches <see cref="TimerCompletedEvent"/> on its owner (mirrors Zero's Timer).</summary>
[Reflected(Category = "Core")]
public sealed class LogicTimerComponent : Component
{
    [ReflectedProperty]
    public float Duration { get; set; } = 1f;

    [ReflectedProperty]
    public bool Repeat { get; set; } = false;

    private float _elapsed;

    protected internal override void Update(float deltaTime)
    {
        _elapsed += deltaTime;
        if (_elapsed < Duration)
        {
            return;
        }

        Owner.Dispatch(new TimerCompletedEvent(this));

        if (Repeat)
        {
            _elapsed -= Duration;
        }
        else
        {
            _elapsed = 0f;
            IsActive = false;
        }
    }
}
