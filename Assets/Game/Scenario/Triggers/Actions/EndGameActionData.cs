using UnityEngine;
using VContainer;

namespace ZE.MechBattle.Scenario
{
    internal class EndGameActionData : ITriggerActionData
    {
        [SerializeField] private SceneEndMode _endMode;

        ITriggerAction ITriggerActionData.Instantiate(IObjectResolver resolver) => new EndGameAction(_endMode, resolver.Resolve<SceneFlagsManager>());
    }

    internal class EndGameAction : ITriggerAction
    {
        private readonly SceneEndMode _endMode;
        private readonly SceneFlagsManager _sceneFlagsManager;

        public EndGameAction(SceneEndMode mode, SceneFlagsManager sceneFlagsManager)
        {
            _endMode = mode;
            _sceneFlagsManager = sceneFlagsManager;
        }

        public void Dispose() { }

        public TriggerUpdateResult Execute()
        {
            _sceneFlagsManager.AddFlag(new SceneEndFlag(_endMode));
            return TriggerUpdateResult.StopAllScenarios;
        }
    }
}
