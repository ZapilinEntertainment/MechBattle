using System.Collections.Generic;

namespace ZE.MechBattle.Scenario
{
    public interface IScenarioTriggerData
    {
        IEnumerable<ITriggerEventData> Events { get; }
        EventsActivationMode EventsActivationMode { get; }

        IEnumerable<ITriggerConditionData> Conditions { get; }
        ConditionCheckMode ConditionsCheckMode { get; }

        IEnumerable<ITriggerActionData> Actions { get; }

        IScenarioTrigger Instantiate(IEventSignaller eventSignaller, IConditionSignaller conditionSignaller, params ITriggerAction[] actions);
    }
}
