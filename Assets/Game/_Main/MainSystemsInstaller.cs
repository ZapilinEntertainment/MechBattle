using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    public class MainSystemsInstaller : FeatureSystemsInstallQueue
    {
        protected override void Configure(ISystemsOperator installer)
        {
            installer.AddSystem<SceneStopSystem>(SystemGroupOrder.AfterDispose);
        }
    }
}
