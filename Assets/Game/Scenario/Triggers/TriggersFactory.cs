using System;
using System.Linq;
using VContainer;

namespace ZE.MechBattle.Scenario
{
    internal class TriggersFactory
    {
        private readonly IObjectResolver _resolver;
        private readonly static IEventSignaller _alwaysActiveEvent = new AlwaysActiveEventSignaller();
        private readonly static IConditionSignaller _alwaysCorrectCondition = new AlwaysCorrectConditionSignaller();

        [Inject]
        public TriggersFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public IScenarioTrigger Create(IScenarioTriggerData triggerData, PlayerKey playerKey)
        {
            // TODO: add disposing of all elements!

            var constructionProtocol = new TriggerConstructionProtocol() { PlayerKey = playerKey };

            var eventSignaller = CreateEventSignaller(triggerData, constructionProtocol);
            var conditionSignaller = CreateConditionSignaller(triggerData);
            var actions = CreateTriggerActions(triggerData);

            var trigger = triggerData.Instantiate(eventSignaller, conditionSignaller, actions);

            return trigger;
        }

        private IEventSignaller CreateEventSignaller(IScenarioTriggerData data, TriggerConstructionProtocol constructionProtocol)
        {
            var triggerEventsData = data.Events;
            var eventMode = data.EventsActivationMode;

            var count = triggerEventsData.Count();
            var triggerEvents = new ITriggerEvent[count];
            if (count == 0)
            {
                UnityEngine.Debug.LogError("trigger data has no events");
                return _alwaysActiveEvent;
            }
            else
            {
                var i = 0;
                foreach (var eventData in triggerEventsData)
                {
                    triggerEvents[i++] = eventData.Instantiate(constructionProtocol, _resolver);
                }

                if (count == 1)
                    return new SingleEventSignaller(triggerEvents[0], eventMode == EventsActivationMode.None);
                else
                    return new MultiEventSignaller(triggerEvents, eventMode);

            }
        }

        private IConditionSignaller CreateConditionSignaller(IScenarioTriggerData data)
        {
            var triggerConditionsData = data.Conditions;
            var checkMode = data.ConditionsCheckMode;

            var count = triggerConditionsData.Count();
            var triggerConditions = new ITriggerCondition[count];
            if (count != 0)
            {
                var i = 0;
                foreach (var eventData in triggerConditionsData)
                {
                    triggerConditions[i++] = eventData.Instantiate(_resolver);
                }

                if (count == 1)
                    return new SingleConditionSignaller(triggerConditions[0], checkMode == ConditionCheckMode.None);
                else
                    return new MultiConditionSignaller(triggerConditions, checkMode);
            }
            else
            {
                return _alwaysCorrectCondition;
            }
        }

        private ITriggerAction[] CreateTriggerActions(IScenarioTriggerData data)
        {
            var count = data.Actions.Count();
            if (count == 0)
            {
                UnityEngine.Debug.LogError("trigger has no actions");
                return Array.Empty<ITriggerAction>();
            }
            else
            {
                var actions = new ITriggerAction[count];
                var i = 0;
                foreach (var actionData in data.Actions)
                {
                    actions[i++] = actionData.Instantiate(_resolver);
                }

                return actions;
            }
        }
    
    }
}
