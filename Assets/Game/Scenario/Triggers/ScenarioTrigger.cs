namespace ZE.MechBattle.Scenario
{
    internal class ScenarioTrigger : IScenarioTrigger
    {
        public ScenarioTrigger(IEventSignaller eventSignaller, IConditionSignaller conditionSignaller, params ITriggerAction[] actions)
        {
            throw new System.NotImplementedException();
        }


        public void Dispose()
        {
            throw new System.NotImplementedException();
        }

        public void Start()
        {
            throw new System.NotImplementedException();
        }

        public void Stop()
        {
            throw new System.NotImplementedException();
        }

        public TriggerUpdateResult Update(float deltaTime)
        {
            throw new System.NotImplementedException();
        }
    }
}
