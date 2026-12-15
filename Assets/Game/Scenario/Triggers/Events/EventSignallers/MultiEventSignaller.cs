using System;
using System.Linq;

namespace ZE.MechBattle.Scenario
{
    internal class MultiEventSignaller : IEventSignaller
    {
        private readonly ITriggerEvent[] _events;
        private readonly EventsActivationMode _eventActivationMode;

        public bool IsInvoked => _eventActivationMode switch
        {
            EventsActivationMode.Any => _events.Any(e => e.IsInvoked),
            EventsActivationMode.All => _events.All(e => e.IsInvoked),
            EventsActivationMode.None => _events.All(e => !e.IsInvoked),
            _ => throw new NotImplementedException()
        };

        public MultiEventSignaller(ITriggerEvent[] events, EventsActivationMode activationMode)
        {
            _events = events;
            _eventActivationMode = activationMode;
        }

        public void Start()
        {
            foreach (var triggerEvent in _events)
                triggerEvent.Start();
        }

        public void Stop()
        {
            foreach (var triggerEvent in _events)
                triggerEvent.Stop();
        }

        public void Dispose()
        {
            foreach (var triggerEvent in _events)
                triggerEvent.Dispose();
        }
    }
}
