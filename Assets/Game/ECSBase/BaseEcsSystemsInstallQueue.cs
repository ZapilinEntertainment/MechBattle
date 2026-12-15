namespace ZE.MechBattle.Ecs
{
    public sealed class BaseEcsSystemsInstallQueue : FeatureSystemsInstallQueue
    {
        protected override void Configure(ISystemsOperator installer)
        {
            installer.AddSystem<InitialDelaySystem>(SystemGroupOrder.EarlyUpdate);

            // ATTENTION: TargetDefineSystem and next TargetValidation are in different systems group
            // because target define system launches a job with World.Handle
            installer.AddSystem<ClosestTargetSearchDelaySystem>(SystemGroupOrder.EarlyUpdate);
            installer.AddSystem<ClosestAttackTargetDefineSystem>(SystemGroupOrder.EarlyUpdate);

            installer.AddSystem<RestorationSystem>(SystemGroupOrder.Default);
            installer.AddSystem<AttackTargetValidationSystem>(SystemGroupOrder.Default);
            installer.AddSystem<AttackTargetSpecificationSystem>(SystemGroupOrder.Default);
            installer.AddSystem<WeaponTargetSelectSystem>(SystemGroupOrder.Default);
            installer.AddSystem<CompositeTargetClearTagSystem>(SystemGroupOrder.AfterDispose);

            installer.AddSystem<TransformDepthAssignSystem>(SystemGroupOrder.TransformUpdates1);
            installer.AddSystem<LocalRotationSystem>(SystemGroupOrder.TransformUpdates1).WithJobScheduling();          
            installer.AddSystem<HierarchyTransformUpdateSyncSystem>(SystemGroupOrder.TransformUpdates1).WithJobScheduling();
            installer.AddSystem<ChildPointsUpdateSystem>(SystemGroupOrder.TransformUpdates2);
            installer.AddSystem<TransformsSyncSystem>(SystemGroupOrder.TransformUpdates2);

            installer.AddSystem<EntityDestructionDelaySystem>(SystemGroupOrder.DisposeTagsSharing);
            installer.AddSystem<LifetimeBindCheckSystem>(SystemGroupOrder.DisposeTagsSharing);
            installer.AddSystem<HierarchyDisposeSyncSystem>(SystemGroupOrder.DisposeTagsSharing);

            installer.AddSystem<ViewDestroyEffectSystem>(SystemGroupOrder.DisposedObjectsOperations);            
            installer.AddSystem<TransformsClearSystem>(SystemGroupOrder.DisposedObjectsOperations);     

            installer.AddSystem<LifetimeTrackingSystem>(SystemGroupOrder.Dispose);
            installer.AddSystem<EntityDisposeSystem>(SystemGroupOrder.Dispose);
            installer.AddSystem<CompletedRequestsClearSystem>(SystemGroupOrder.Dispose);
        }
    }
}
