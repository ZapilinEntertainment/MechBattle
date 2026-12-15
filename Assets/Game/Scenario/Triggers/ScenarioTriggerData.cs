using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZE.MechBattle.Scenario
{
    [Serializable]
    internal class ScenarioTriggerData : IScenarioTriggerData
    {
        [SerializeReference] private ITriggerEventData[] _events;
        [field: SerializeField] public EventsActivationMode EventsActivationMode { get; private set; }

        [Space]
        [SerializeReference] private ITriggerConditionData[] _conditions;
        [field: SerializeField] public ConditionCheckMode ConditionsCheckMode { get; private set; }

        [Space]
        [SerializeReference] private ITriggerActionData[] _actions;

       

       

        IEnumerable<ITriggerEventData> IScenarioTriggerData.Events => _events;

        IEnumerable<ITriggerConditionData> IScenarioTriggerData.Conditions => _conditions;

        IEnumerable<ITriggerActionData> IScenarioTriggerData.Actions => _actions;

        public IScenarioTrigger Instantiate(IEventSignaller eventSignaller, IConditionSignaller conditionSignaller, params ITriggerAction[] actions) => 
            new ScenarioTrigger(eventSignaller, conditionSignaller, actions);
    }
}
