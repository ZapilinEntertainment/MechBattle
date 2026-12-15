using System;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerEvent : ITriggerElement
    {
        bool IsInvoked { get; }
    
    }
}
