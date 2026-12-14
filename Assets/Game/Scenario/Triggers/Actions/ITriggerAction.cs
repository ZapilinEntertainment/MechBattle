using System;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerAction : IDisposable
    {
        TriggerUpdateResult Execute();    
    }
}
