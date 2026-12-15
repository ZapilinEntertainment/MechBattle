using System;

namespace ZE.MechBattle.Scenario
{
    [Flags]
    public enum TriggerUpdateResult : byte
    {
        ContinueExecution = 0,
        StopPlayerScenarios = 1 << 0,
        StopAllScenarios = 1 << 1,    
        RemoveScenario = 1 << 2,
        RESERVED = 1 << 3,
    }
}
