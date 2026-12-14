using VContainer;

namespace ZE.MechBattle.GameStates
{
    public class SceneGameState : GameState<SceneStateKey>, ISceneController
    {

        [Inject]
        public SceneGameState()
        {
        }

        public override void OnEnter() 
        {
        }

        public override void OnExit() 
        {
        }

        public void OnSceneShouldEnd(SceneEndMode mode)
        {
            switch (mode)
            {
                case SceneEndMode.Defeat: SwitchState(SceneStateKey.Fail); break;
                case SceneEndMode.Victory: SwitchState(SceneStateKey.Victory);break;
                default: throw new System.NotImplementedException();
            }
        }
    }
}
