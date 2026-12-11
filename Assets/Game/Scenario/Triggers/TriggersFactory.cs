using System.Linq;
using VContainer;

namespace ZE.MechBattle.Scenario
{
    internal class TriggersFactory
    {
        private readonly IObjectResolver _resolver;

        [Inject]
        public TriggersFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public IScenarioTrigger Create(IScenarioTriggerData triggerData, PlayerKey playerKey)
        {
            var eventSignaller = CreateEventSignaller(triggerData);
            var conditionSignaller = CreateConditionSignaller(triggerData);
            var actions = CreateTriggerActions(triggerData);

            var trigger = triggerData.Instantiate(eventSignaller, conditionSignaller, actions);

            return trigger;
        }

        private IEventSignaller CreateEventSignaller(IScenarioTriggerData data)
        {
            throw new System.NotImplementedException();
        }

        private IConditionSignaller CreateConditionSignaller(IScenarioTriggerData data)
        {
            throw new System.NotImplementedException();
        }

        private ITriggerAction[] CreateTriggerActions(IScenarioTriggerData data)
        {
            throw new System.NotImplementedException();
        }
    
    }
}
