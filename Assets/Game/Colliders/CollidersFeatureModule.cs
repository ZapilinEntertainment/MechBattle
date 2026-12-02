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
            builder.Register<ColliderOwnityApplier>(Lifetime.Scoped);
            builder.Register<CollidersTable>(Lifetime.Scoped);            
            builder.Register<ViewPartConnectionsList>(Lifetime.Scoped);
            builder.Register<CollidersFactory>(Lifetime.Scoped);
            builder.Register<ColliderAddRequestsFactory>(Lifetime.Scoped);
        }
    }
}
