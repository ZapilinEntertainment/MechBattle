using System;
using VContainer;

namespace ZE.MechBattle.Scenario
{
    [Serializable]
    internal class PlayerVehicleDestroyedEventData : ITriggerEventData
    {
        public ITriggerEvent Instantiate(IObjectResolver resolver)
        {
            throw new System.NotImplementedException();
        }
    }

    internal class PlayerVehicleDestroyedEvent : ITriggerEvent
    {
        public bool IsInvoked => throw new NotImplementedException();

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
