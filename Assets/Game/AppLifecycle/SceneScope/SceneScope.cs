using Unity.Collections;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using ZE.MechBattle.Navigation;
using ZE.MechBattle.GameStates;

namespace ZE.MechBattle
{
    public class SceneScope : FeaturedScopeBase<ISceneFeatureScopeInstaller, ISceneFeatureInitializer, ISceneFeaturePostInitializer>
    {
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);
            gameObject.name = nameof(SceneScope);

            builder.Register<TimeController>(Lifetime.Singleton);

            builder.Register<TransformAccessManager>(Lifetime.Singleton);
            builder.Register<SceneFlagsManager>(Lifetime.Singleton);
            builder.Register<RestorablesList>(Lifetime.Singleton);            

            RegisterStates(builder);            

#if UNITY_EDITOR
            UnityEngine.Debug.Log("scene scope configured");
#endif
        }

        protected override void FeatureInitialize(ISceneFeatureInitializer initializer, IObjectResolver resolver) =>
            initializer.OnSceneContainerBuilt(resolver);

        protected override void FeaturePostInitialize(ISceneFeaturePostInitializer postInitializer, IObjectResolver resolver) =>
            postInitializer.OnSceneContainerPostBuilt(resolver);

        protected override void Install(ISceneFeatureScopeInstaller installer, IContainerBuilder containerBuilder) =>
            installer.SceneScopeInstall(containerBuilder);


        private void RegisterStates(IContainerBuilder builder)
        {
            builder.Register<SceneLoadingState>(Lifetime.Singleton);
            builder.Register<ISceneController, SceneGameState>(Lifetime.Singleton).AsSelf();
            builder.Register<SceneFailState>(Lifetime.Singleton);
            builder.Register<SceneVictoryState>(Lifetime.Singleton);

            builder.RegisterEntryPoint<SceneStateMachine>(Lifetime.Singleton);

            builder.Register<UIFailWindowWorker>(Lifetime.Transient);
            builder.Register<UIVictoryWindowWorker>(Lifetime.Transient);
        }
    }
}
