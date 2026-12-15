namespace ZE.MechBattle.Scenario
{
    internal class AlwaysCorrectConditionSignaller : IConditionSignaller
    {
        public bool IsConditionMet => true;

        public void Dispose() { }
        public void Start() { }
        public void Stop() { }
    }
}
