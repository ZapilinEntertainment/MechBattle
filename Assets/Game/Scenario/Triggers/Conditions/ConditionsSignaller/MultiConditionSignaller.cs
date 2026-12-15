using System;
using System.Linq;

namespace ZE.MechBattle.Scenario
{
    public class MultiConditionSignaller : IConditionSignaller
    {
        public bool IsConditionMet => _checkMode switch
        {
            ConditionCheckMode.Any => _conditions.Any(e => e.IsConditionMet),
            ConditionCheckMode.All => _conditions.All(e => e.IsConditionMet),
            ConditionCheckMode.None => _conditions.All(e => !e.IsConditionMet),
            _ => throw new NotImplementedException()
        };
        private readonly ITriggerCondition[] _conditions;
        private readonly ConditionCheckMode _checkMode;

        public MultiConditionSignaller(ITriggerCondition[] conditions, ConditionCheckMode checkMode)
        {
            _conditions = conditions;
            _checkMode = checkMode;
        }

        public void Start()
        {
            foreach (var condition in _conditions)
                condition.Start();
        }

        public void Stop()
        {
            foreach (var condition in _conditions)
                condition.Stop();
        }

        public void Dispose()
        {
            foreach (var condition in _conditions)
                condition.Dispose();
        }
    }
}
