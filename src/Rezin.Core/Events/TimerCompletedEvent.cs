using Rezin.Core.Components;

namespace Rezin.Core.Events;

public sealed class TimerCompletedEvent(LogicTimerComponent timer) : GameEvent
{
    public LogicTimerComponent Timer { get; } = timer;
}
