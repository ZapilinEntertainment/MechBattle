using System.Collections.Generic;
using UnityEngine;

namespace ZE.MechBattle.Scenario
{
    public class ScenarioTriggersDataContainer : MonoBehaviour
    {
        [field: SerializeField] public PlayerKey PlayerKey { get; private set; }
        [SerializeReference] private IScenarioTriggerData[] _triggers;
        public IReadOnlyList<IScenarioTriggerData> Triggers => _triggers;
    }
}
