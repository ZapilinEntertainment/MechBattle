using System;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerElement : IDisposable
    {
        void Start();
        void Stop();
    
    }
}
