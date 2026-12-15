using System;

namespace ZE.MechBattle.Scenario
{
    public interface IConditionSignaller : ITriggerElement
    {
        bool IsConditionMet { get; }
    
    }
}
