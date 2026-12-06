using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.Views
{
    public class ViewFeatureSystemsQueue : FeatureSystemsInstallQueue
    {
        protected override void Configure(ISystemsOperator installer)
        {
            installer.AddSystem<ViewRequestsHandleSystem>(SystemGroupOrder.ViewsLoading);
            installer.AddSystem<UpdateSubViewAwaitingEntitiesSystem>(SystemGroupOrder.ViewsLoading);
            installer.AddSystem<ViewPartAssignSystem>(SystemGroupOrder.ViewsLoading);

            installer.AddSystem<ViewsDisposeSystem>(SystemGroupOrder.DisposedObjectsOperations);

            installer
                .AddSystem<ViewVisibilityHexSectorCheckSystem>(SystemGroupOrder.Default)
                .WithJobScheduling();
            installer
                .AddSystem<VisibilityLimitCheckSystem>(SystemGroupOrder.Default)
                .WithJobScheduling();

            installer.AddSystem<VirtualViewsRenderSystem>(SystemGroupOrder.Default+1);

            installer.AddSystem<FinalViewApplicationSystem>(SystemGroupOrder.AfterDispose);

            // ILateSystem-s:
            installer.AddSystem<HexSectorsVisibilityRecalculationSystem>(SystemGroupOrder.EarlyUpdate);
            installer
                .AddSystem<HexSectorsVisibilityCheckSystem>(SystemGroupOrder.EarlyUpdate + 1)
                .AsInterface<HexSectorsVisibilityCheckSystem, IVisibleHexList>();
        }
    }
}
