using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZE.MechBattle.Scenario
{
    [Serializable]
    internal class SimpleTriggerData : IScenarioTriggerData
    {
        [SerializeReference] private ITriggerEventData _eventData;
        [SerializeReference] private ITriggerActionData _actionData;

        public IEnumerable<ITriggerConditionData> Conditions => Array.Empty<ITriggerConditionData>();

        public IEnumerable<ITriggerEventData> Events
        {
            get
            {
                if (_eventData != null)
                    yield return _eventData;
            }
        }

        public IEnumerable<ITriggerActionData> Actions
        {
            get
            {
                if (_actionData != null)
                    yield return _actionData;
            }
        }

        public EventsActivationMode EventsActivationMode => EventsActivationMode.All;

        public ConditionCheckMode ConditionsCheckMode => ConditionCheckMode.All;

        public IScenarioTrigger Instantiate(IEventSignaller eventSignaller, IConditionSignaller conditionSignaller, params ITriggerAction[] actions) =>
            new ScenarioTrigger(eventSignaller, conditionSignaller, actions);
    }
}
