using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZE.MechBattle.Scenario
{
    internal class SimpleTriggerData : IScenarioTriggerData
    {
        [SerializeField] private ITriggerConditionData _conditionData;
        [SerializeField] private ITriggerActionData _actionData;

        public IEnumerable<ITriggerEventData> Events => Array.Empty<ITriggerEventData>();

        public IEnumerable<ITriggerConditionData> Conditions
        {
            get
            {
                if (_conditionData != null)
                    yield return _conditionData;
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
