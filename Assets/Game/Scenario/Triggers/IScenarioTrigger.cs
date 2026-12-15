using System;

namespace ZE.MechBattle.Scenario
{
    public interface IScenarioTrigger : IDisposable
    {
        void Start();
        TriggerUpdateResult Update(float deltaTime);
        void Stop();
    }
}
