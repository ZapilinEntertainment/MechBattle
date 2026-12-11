using System;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerEvent : IDisposable
    {
        bool IsInvoked { get; }
    
    }
}
