using VContainer;
using VContainer.Unity;
using ZE.MechBattle.Ecs;
using static ZE.MechBattle.Ecs.FeatureSystemsInstallQueue;

namespace ZE.MechBattle.FactionControls
{
    public static class FactionControlStrategiesSubfeature
    {
        public static void SceneScopeInstall(IContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterEntryPoint<FactionControllersInitializer>();
        }

        public static void InstallSystems(ISystemsOperator systemsOperator)
        {
            systemsOperator
                .AddSystem<FreeUnitsAssignmentCalculationSystem>(SystemGroupOrder.SquadUpdates - 2)
                .AsInterface<FreeUnitsAssignmentCalculationSystem, IFreeUnitsAssignmentData>()
                .WithJobScheduling();
            systemsOperator
                .AddSystem<FreeUnitsAssignmentApplySystem>(SystemGroupOrder.SquadUpdates - 1);

            systemsOperator
                .AddSystem<HexCaptureStrategyCalculationSystem>(SystemGroupOrder.SquadUpdates + 1)
                .AsInterface<HexCaptureStrategyCalculationSystem, IHexCaptureStrategyData>()
                .WithJobScheduling();
            systemsOperator
                .AddSystem<HexCaptureStrategyApplySystem>(SystemGroupOrder.SquadUpdates + 2);

        }
    }
}
