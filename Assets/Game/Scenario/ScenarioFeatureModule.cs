using System;
using VContainer;
using VContainer.Unity;

namespace ZE.MechBattle.Scenario
{
    [Serializable]
    public class ScenarioFeatureModule : IFeatureModule, ISceneFeatureScopeInstaller
    {
        public void SceneScopeInstall(IContainerBuilder builder)
        {
            builder.Register<TriggerEventsApplier>(Lifetime.Singleton);
            builder.Register<TriggerConditionsApplier>(Lifetime.Singleton);
            builder.Register<TriggerActionsApplier>(Lifetime.Singleton);

            builder.Register<TriggersFactory>(Lifetime.Singleton);
            builder.Register<PlayerTriggersList>(Lifetime.Singleton);

            builder.RegisterEntryPoint<ScenarioTriggersInitializer>();
        }
    }
}
