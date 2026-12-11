using System;
using System.Collections.Generic;

namespace ZE.MechBattle.Scenario
{
    internal class PlayerTriggersList : Dictionary<PlayerKey, List<IScenarioTrigger>>, IDisposable
    {
        public List<IScenarioTrigger> GetOrCreateTriggersList(PlayerKey playerKey)
        {
            if (!TryGetValue(playerKey, out var list))
            {
                list = new List<IScenarioTrigger>(capacity:4);
                Add(playerKey, list);
            }
            return list;
        }

        /// <returns>elements left in list</returns>
        public int RemovePlayerTriggersByList(PlayerKey playerKey, IReadOnlyList<IScenarioTrigger> triggers)
        {
            if (!TryGetValue(playerKey, out var list))
                return -1;
            
            foreach (var trigger in triggers)
            {                
                list.Remove(trigger);
                trigger.Dispose();
            }
            return list.Count;
        }

        public void RemoveEmptyLists()
        {
            throw new NotImplementedException();
        }

        public void StopAllPlayerScenarios(PlayerKey playerKey)
        {
            throw new NotImplementedException();
        }

        public void StopAllScenarios()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            foreach (var triggersList in Values)
            {
                foreach (var trigger in triggersList)
                    trigger.Dispose();
            }
            Clear();
        }
    }
}
