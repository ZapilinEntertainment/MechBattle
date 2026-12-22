using System;
using VContainer;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    [Serializable]
    public class MainModule : EcsFeatureModule<MainSystemsInstaller>
    {
        protected override MainSystemsInstaller CreateQueue() => new();

        public override void SceneScopeInstall(IContainerBuilder builder)
        {
            base.SceneScopeInstall(builder);
            builder.Register<SceneMessageBroker>(Lifetime.Singleton);
        }
    }
}
