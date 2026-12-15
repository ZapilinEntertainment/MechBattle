namespace ZE.MechBattle.GameStates
{
    public class SceneVictoryState : GameState<SceneStateKey>
    {
        public override void OnEnter()
        {
            UnityEngine.Debug.Log("victory!");
            throw new System.NotImplementedException();
        }

        public override void OnExit()
        {
            throw new System.NotImplementedException();
        }
    }
}
