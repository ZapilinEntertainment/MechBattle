namespace ZE.MechBattle.Scenario
{
    internal class SingleEventSignaller : IEventSignaller
    {
        public bool IsInvoked => _event.IsInvoked ^ _isInverted;
        private readonly ITriggerEvent _event;
        private readonly bool _isInverted;

        public SingleEventSignaller(ITriggerEvent triggerEvent, bool inverted = false)
        {
            _event = triggerEvent;
            _isInverted = inverted;
        }

        public void Start() => _event.Start();
        public void Stop() => _event.Stop();
        public void Dispose() => _event.Dispose();
    }
}
