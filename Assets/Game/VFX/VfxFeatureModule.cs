using System;
using UnityEngine;
using VContainer;
using ZE.MechBattle.Ecs;
using ZE.MechBattle.Vfx;

namespace ZE.MechBattle
{
    [Serializable]
    public class VfxFeatureModule : EcsFeatureModule<VfxFeatureSystemsInstallQueue>, IAppFeatureScopeInstaller, ISessionAsyncResourceLoader, ISessionFeatureScopeInstaller
    {
        protected override VfxFeatureSystemsInstallQueue CreateQueue() => new();
        private LineDrawer _lineDrawerPrefab;

        public override void SceneScopeInstall(IContainerBuilder builder)
        {
            base.SceneScopeInstall(builder);
            builder.Register<VfxRequestsFactory>(Lifetime.Scoped);
        }

        void IAppFeatureScopeInstaller.AppScopeInstall(IContainerBuilder builder)
        {
            builder.Register<VfxManager>(Lifetime.Singleton);            
            builder.Register<VfxEffectPlayersFactory>(Lifetime.Singleton);

            IFeatureInstaller.RegisterScriptable<VfxData>(builder);
        }

        async Awaitable<IResourceBinder> ISessionAsyncResourceLoader.LoadSessionResourcesAsync(IObjectResolver resolver)
        {
            _lineDrawerPrefab = await AssetsManager.LoadComponentAssetDirectly<LineDrawer>(LineDrawer.ASSET_PATH);

            var prefab = await AssetsManager.LoadComponentAssetDirectly<RayEffectView>("default_ray_effect_view");
            return new KeyedResourceBinding<RayEffectView, string>(prefab, DevelopConstants.DEFAULT_RAY_EFFECT_ID);
        }

        void ISessionFeatureScopeInstaller.SessionScopeInstall(IContainerBuilder builder)
        {
            builder.Register<RayEffectFactory>(Lifetime.Singleton); // required resource loading first (otherwise return back to app scope loading

            var lineDrawerFactory = new LineDrawerFactory(_lineDrawerPrefab, hostOfPools: null, "line_drawers");
            builder.RegisterInstance(lineDrawerFactory);
        }
    }
}
