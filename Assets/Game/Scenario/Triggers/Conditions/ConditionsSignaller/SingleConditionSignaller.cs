namespace ZE.MechBattle.Scenario
{
    internal class SingleConditionSignaller : IConditionSignaller
    {
        public bool IsConditionMet => _condition.IsConditionMet ^ _isInverted;
        private readonly ITriggerCondition _condition;
        private readonly bool _isInverted;

        public SingleConditionSignaller(ITriggerCondition condition, bool isInverted)
        {
            _condition = condition;
            _isInverted = isInverted;
        }

        public void Start() => _condition.Start();

        public void Stop() => _condition.Stop();

        public void Dispose() => _condition.Dispose();
    }
}
