using UnityEngine;
using VContainer;

namespace ZE.MechBattle.Scenario
{
    internal class EndGameActionData : ITriggerActionData
    {
        [SerializeField] private GameEndMode _endMode;

        ITriggerAction ITriggerActionData.Instantiate(IObjectResolver resolver) => new EndGameAction(_endMode);
    }

    internal class EndGameAction : ITriggerAction
    {
        private readonly GameEndMode _endMode;

        public EndGameAction(GameEndMode mode) => _endMode = mode;

        public void Dispose() { }
    }
}
