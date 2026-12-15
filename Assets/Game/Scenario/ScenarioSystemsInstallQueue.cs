using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.Scenario
{
    public class ScenarioSystemsInstallQueue : FeatureSystemsInstallQueue
    {
        protected override void Configure(ISystemsOperator installer)
        {
            installer.AddSystem<ScenarioUpdateSystem>(SystemGroupOrder.AfterDispose);
        }
    }
}
