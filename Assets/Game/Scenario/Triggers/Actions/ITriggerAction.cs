using System;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerAction : ITriggerElement
    {
        TriggerUpdateResult Execute();    
    }
}
