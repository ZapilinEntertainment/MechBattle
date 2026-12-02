using VContainer;
using ZE.MechBattle.Ecs;
using ZE.MechBattle.Damage;
using System;

namespace ZE.MechBattle
{
    [Serializable]
    public class DamageFeatureModule : EcsFeatureModule<DamageSystemsInstallQueue>
    {
        protected override DamageSystemsInstallQueue CreateQueue() => new();

        public override void SceneScopeInstall(IContainerBuilder builder)
        {
            base.SceneScopeInstall(builder);
            builder.Register<DamageApplier>(Lifetime.Scoped);
            builder.Register<DamageRequestsList>(Lifetime.Scoped);
            builder.Register<IReceivedDamageList, ReceivedDamageList>(Lifetime.Scoped).AsSelf();
            builder.Register<IBuildingFeatureApplier, BuildingDamageablePartApplier>(Lifetime.Singleton);

            ExplosionSubfeatureInstaller.OnSceneScopeInstall(builder);
        }
    }
}
