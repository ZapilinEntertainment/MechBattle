namespace ZE.MechBattle.Scenario
{
    internal class AlwaysActiveEventSignaller : IEventSignaller
    {
        public bool IsInvoked => true;

        public void Dispose() { }
        public void Start() { }
        public void Stop() { }
    }
}
