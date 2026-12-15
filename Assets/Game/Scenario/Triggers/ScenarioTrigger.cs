namespace ZE.MechBattle.Scenario
{
    internal class ScenarioTrigger : IScenarioTrigger
    {
        private readonly IEventSignaller _eventSignaller;
        private readonly IConditionSignaller _conditionSignaller;
        private readonly ITriggerAction[] _actions;

        public ScenarioTrigger(IEventSignaller eventSignaller, IConditionSignaller conditionSignaller, params ITriggerAction[] actions)
        {
            _eventSignaller = eventSignaller;
            _conditionSignaller = conditionSignaller;
            _actions = actions;
        }


        public void Dispose()
        {
            _eventSignaller.Dispose();
            _conditionSignaller.Dispose();
            foreach (var action in _actions)
                action.Dispose();
        }

        public void Start() 
        {
            _eventSignaller.Start();
            _conditionSignaller.Start();
            foreach (var action in _actions)
                action.Start();
        }


        public void Stop() 
        {
            _eventSignaller.Stop();
            _conditionSignaller.Stop();
            foreach (var action in _actions)
                action.Stop();
        }

        public TriggerUpdateResult Update(float deltaTime)
        {
            if (!_eventSignaller.IsInvoked || !_conditionSignaller.IsConditionMet)
                return TriggerUpdateResult.ContinueExecution;

            var resultMask = TriggerUpdateResult.ContinueExecution;
            foreach (var action in _actions)
            {
                resultMask |= action.Execute();
            }

            return resultMask;
        }
    }
}
