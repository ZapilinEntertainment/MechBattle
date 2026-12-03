using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    public class ColliderSystemsInstaller : FeatureSystemsInstallQueue
    {
        protected override void Configure(ISystemsOperator installer)
        {
            installer.AddSystem<CollidersCreateSystem>(SystemGroupOrder.ViewsLoading);
            installer.AddSystem<CollidersRegistrationCeaseSystem>(SystemGroupOrder.DisposedObjectsOperations);

            installer.AddSystemWithJobScheduling<CollidersActivityRecalculationSystem>(SystemGroupOrder.ViewsLoading);
            installer.AddSystem<CollidersActivityChangeSystem>(SystemGroupOrder.ViewsLoading + 1);
        }
    }
}
