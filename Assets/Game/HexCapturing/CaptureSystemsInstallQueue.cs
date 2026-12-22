using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    public class CaptureSystemsInstallQueue : FeatureSystemsInstallQueue
    {
        protected override void Configure(ISystemsOperator installer)
        {
            installer.AddSystem<HexCaptureStatusCalculationSystem>(SystemGroupOrder.PostMovement);
            installer.AddSystem<EntitiesCaptureSystem>(SystemGroupOrder.PostMovement);
            installer.AddSystem<HexBorderDrawSystem>(SystemGroupOrder.PostMovement + 1);

            installer.AddSystem<TagsClearSystem<HexOwnerChangedTag>>(SystemGroupOrder.AfterDispose);
            installer.AddSystem<TagsClearSystem<HexCaptureConflictTag>>(SystemGroupOrder.AfterDispose);

        }
    }
}
