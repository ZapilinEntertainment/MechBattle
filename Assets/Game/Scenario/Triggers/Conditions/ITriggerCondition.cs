using System;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerCondition : ITriggerElement
    {
        bool IsConditionMet { get; }
    }
}
