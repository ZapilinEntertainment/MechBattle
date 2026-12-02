using VContainer;
using VContainer.Unity;
using ZE.MechBattle.Ecs;
using ZE.MechBattle.Colliders;
using System;

namespace ZE.MechBattle
{
    [Serializable]
    public class CollidersFeatureModule : EcsFeatureModule<ColliderSystemsInstaller>, IAppFeatureScopeInstaller, ISceneFeatureScopeInstaller
    {
        protected override ColliderSystemsInstaller CreateQueue() => new();

        void IAppFeatureScopeInstaller.AppScopeInstall(IContainerBuilder builder)
        {
            builder.RegisterComponentOnNewGameObject<CollidersPool>(Lifetime.Singleton);
        }

        void ISceneFeatureScopeInstaller.SceneScopeInstall(IContainerBuilder builder)
        {
            base.SceneScopeInstall(builder);
            builder.Register<ColliderOwnityApplier>(Lifetime.Singleton);
            builder.Register<CollidersTable>(Lifetime.Singleton);            
            builder.Register<ViewPartConnectionsList>(Lifetime.Singleton);
            builder.Register<CollidersFactory>(Lifetime.Singleton);
            builder.Register<ColliderAddRequestsFactory>(Lifetime.Singleton);

            builder.Register<IUnitFeatureApplier, UnitColliderApplier>(Lifetime.Singleton);
        }
    }
}
