using System;
using System.Collections.Generic;
using Unity.IL2CPP.CompilerServices;
using VContainer;
using ZE.MechBattle.Scenario;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    internal sealed class ScenarioUpdateSystem : PausableSystem
    {
        private readonly PlayerTriggersList _allTriggersList;
        private readonly List<IScenarioTrigger> _clearList = new (capacity: 4);

        [Inject]
        public ScenarioUpdateSystem(SceneFlagsManager flags, PlayerTriggersList triggersList) : base(flags)
        {
            _allTriggersList = triggersList;
        }

        public override void OnAwake()
        {
            
        }

        protected override void UnpausedUpdate(float deltaTime)
        {
            var stopAllScenarios = false;
            var listCheckRequired = false;

            foreach (var triggerKvp in _allTriggersList)
            {
                var playerKey = triggerKvp.Key;
                var triggersList = triggerKvp.Value;

                foreach (var scenarioTrigger in triggersList)
                {
                    var updateResult = (int)scenarioTrigger.Update(deltaTime);

                    if (MathExtensions.HasFlag(updateResult, (int)TriggerUpdateResult.RemoveScenario))
                        _clearList.Add(scenarioTrigger);

                    if (MathExtensions.HasFlag(updateResult, (int)TriggerUpdateResult.StopAllScenarios))
                    {
                        stopAllScenarios = true;
                        break;
                    }

                    if (MathExtensions.HasFlag(updateResult, (int)TriggerUpdateResult.StopPlayerScenarios))
                    {
                        _allTriggersList.StopAllPlayerScenarios(playerKey);
                        listCheckRequired = true;
                        break;
                    }                    
                }

                if (_clearList.Count != 0)
                {
                    var elementsCount = _allTriggersList.RemovePlayerTriggersByList(playerKey, _clearList);
                    _clearList.Clear();
                    listCheckRequired |= elementsCount == 0;
                }

                if (stopAllScenarios)
                {
                    _allTriggersList.StopAllScenarios();
                    break;
                }                    
            }

            if (listCheckRequired)
                _allTriggersList.RemoveEmptyLists();
        }
    }
}