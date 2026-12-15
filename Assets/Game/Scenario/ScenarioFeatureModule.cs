using System;
using VContainer;
using VContainer.Unity;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.Scenario
{
    [Serializable]
    public class ScenarioFeatureModule : EcsFeatureModule<ScenarioSystemsInstallQueue>, ISceneFeatureScopeInstaller
    {
        public override void SceneScopeInstall(IContainerBuilder builder)
        {
            base.SceneScopeInstall(builder);
            builder.Register<TriggerEventsApplier>(Lifetime.Singleton);
            builder.Register<TriggerConditionsApplier>(Lifetime.Singleton);
            builder.Register<TriggerActionsApplier>(Lifetime.Singleton);

            builder.Register<TriggersFactory>(Lifetime.Singleton);
            builder.Register<PlayerTriggersList>(Lifetime.Singleton);

            builder.RegisterEntryPoint<ScenarioTriggersInitializer>();
        }

        protected override ScenarioSystemsInstallQueue CreateQueue() => new();
    }
}
