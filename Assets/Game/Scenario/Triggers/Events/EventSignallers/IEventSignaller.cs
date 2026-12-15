using System;

namespace ZE.MechBattle.Scenario
{
    public interface IEventSignaller : ITriggerElement
    {
        bool IsInvoked { get; }
    }
}
