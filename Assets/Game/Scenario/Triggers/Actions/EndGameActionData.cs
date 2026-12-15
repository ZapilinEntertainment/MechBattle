using System;
using UnityEngine;
using VContainer;

namespace ZE.MechBattle.Scenario
{
    [Serializable]
    internal class EndGameActionData : ITriggerActionData
    {
        [SerializeField] private SceneEndMode _endMode;

        ITriggerAction ITriggerActionData.Instantiate(IObjectResolver resolver) => new EndGameAction(_endMode, resolver.Resolve<SceneFlagsManager>());
    }

    internal class EndGameAction : OneShotTriggerAction
    {
        private readonly SceneEndMode _endMode;
        private readonly SceneFlagsManager _sceneFlagsManager;

        public EndGameAction(SceneEndMode mode, SceneFlagsManager sceneFlagsManager)
        {
            _endMode = mode;
            _sceneFlagsManager = sceneFlagsManager;
        }

        public override bool TryActivate(out TriggerUpdateResult result)
        {
            _sceneFlagsManager.AddFlag(new SceneEndFlag(_endMode));
            result = TriggerUpdateResult.StopAllScenarios;
            return true;
        }
    }
}
