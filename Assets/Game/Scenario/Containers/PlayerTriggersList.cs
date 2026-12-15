using System;
using System.Collections;
using System.Collections.Generic;

namespace ZE.MechBattle.Scenario
{
    internal class PlayerTriggersList : IDisposable, IEnumerable<KeyValuePair<PlayerKey, IReadOnlyCollection<IScenarioTrigger>>>
    {
        public IEnumerator<KeyValuePair<PlayerKey, IReadOnlyCollection<IScenarioTrigger>>> GetEnumerator()
        {
            foreach (var kvp in _playerTriggers)
                yield return new KeyValuePair<PlayerKey, IReadOnlyCollection<IScenarioTrigger>>(kvp.Key, kvp.Value);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private readonly Dictionary<PlayerKey, List<IScenarioTrigger>> _playerTriggers = new(2);

        public List<IScenarioTrigger> GetOrCreateTriggersList(PlayerKey playerKey)
        {
            if (!_playerTriggers.TryGetValue(playerKey, out var list))
            {
                list = new List<IScenarioTrigger>(capacity:4);
                _playerTriggers.Add(playerKey, list);
            }
            return list;
        }

        /// <returns>elements left in list</returns>
        public int RemoveSelectedTriggers(PlayerKey playerKey, IReadOnlyList<IScenarioTrigger> selectionList)
        {
            if (!_playerTriggers.TryGetValue(playerKey, out var list))
                return -1;
            
            foreach (var trigger in selectionList)
            {                
                list.Remove(trigger);
                trigger.Dispose();
            }
            return list.Count;
        }

        public void RemoveEmptyLists()
        {
            List<PlayerKey> _clearList = null;
            foreach (var kvp in _playerTriggers)
            {
                if (kvp.Value.Count == 0)
                {
                    _clearList ??= new();
                    _clearList.Add(kvp.Key);
                }
            }

            if (_clearList != null)
                foreach (var key in _clearList)
                {
                    _playerTriggers.Remove(key);
                }
        }

        public void RemoveAllPlayerTriggers(PlayerKey playerKey)
        {
            if (!_playerTriggers.TryGetValue(playerKey, out var triggersList))
                return;

            foreach (var trigger in triggersList)
            {
                trigger.Dispose();
            }
            _playerTriggers.Remove(playerKey);
        }

        public void StopAllPlayerScenarios(PlayerKey playerKey)
        {
            if (!_playerTriggers.TryGetValue(playerKey, out var triggers))
                return;

            foreach (var trigger in triggers)
            {
                trigger.Stop();
            }
        }

        public void StopAllScenarios()
        {
            foreach (var kvp in _playerTriggers)
            {
                foreach (var trigger in kvp.Value)
                {
                    trigger.Stop();
                }
            }
        }

        public void Dispose()
        {
            foreach (var triggersList in _playerTriggers.Values)
            {
                foreach (var trigger in triggersList)
                    trigger.Dispose();
            }
            _playerTriggers.Clear();
        }

      
    }
}
