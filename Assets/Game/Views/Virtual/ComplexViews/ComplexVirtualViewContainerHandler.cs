using Scellecs.Morpeh;
using Unity.Mathematics;
using UnityEngine;
using VContainer;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.Views
{
    public class ComplexVirtualViewContainerHandler : ISpecifiedViewContainerHandler
    {
        public ViewMode ViewMode => ViewMode.ComplexVirtual;        
        private readonly Stash<ViewPartKeyComponent> _viewPartKeys;
        private readonly Stash<VirtualViewComponent> _virtualViews;
        private readonly Stash<ParentEntityComponent> _parents;
        private readonly Stash<FactionColorApplicableTag> _colorTags;
        private readonly Stash<PlayerAffinityChangedTag> _playerAffinityChangedTags;
        private readonly Stash<ViewContainerComponent> _viewContainers;

        private readonly ComplexVirtualViewApplier _viewApplier;
        private readonly ColouredMaterialsDepot _colouredMaterialsDepot;
        private readonly FinalViewFunctionalApplier _finalViewFunctionalApplier;
        private readonly ViewSynchronizationApplier _viewSyncApplier;
        private readonly TransformAspectHandler _transformAspectHandler;
        private readonly World _world;
        private readonly ViewPartsConnectionApplier _viewPartConnectionApplier;

        [Inject]
        public ComplexVirtualViewContainerHandler(
            ComplexVirtualViewApplier virtualViewApplier, 
            World world,
            MaterialsDepot materialsDepot,
            ColouredMaterialsDepot colouredMaterialsDepot,
            FinalViewFunctionalApplier finalViewFunctionalApplier,
            TransformAspectHandler transformAspectHandler,
            ViewSynchronizationApplier viewSynchronizationApplier,
            ViewPartsConnectionApplier viewPartsConnectionApplier)
        {
            _viewApplier = virtualViewApplier;
            _colouredMaterialsDepot = colouredMaterialsDepot;
            _finalViewFunctionalApplier = finalViewFunctionalApplier;
            _world = world;
            _transformAspectHandler = transformAspectHandler;
            _viewSyncApplier = viewSynchronizationApplier;
            _viewPartConnectionApplier = viewPartsConnectionApplier;

            _viewPartKeys = _world.GetStash<ViewPartKeyComponent>();
            _virtualViews = _world.GetStash<VirtualViewComponent>();
            _parents = _world.GetStash<ParentEntityComponent>();
            _colorTags = _world.GetStash<FactionColorApplicableTag>();
            _viewContainers = _world.GetStash<ViewContainerComponent>();
            _playerAffinityChangedTags = _world.GetStash<PlayerAffinityChangedTag>();
        }

        public void AddViewIntoContainer(ISpecifiedViewContainerHandler.ViewAdditionProtocol protocol)
        {
            var virtualView = protocol.View as VirtualView;
            _viewApplier.AddPartView(protocol.ViewEntity, ViewPartKey.Undefined, virtualView.ViewData, protocol.LocalPos, protocol.LocalRot, protocol.ViewContainer as VirtualViewContainer);
        }

        public bool TryGetViewPart(IViewContainer viewContainer, ViewPartKey viewPartKey, out IView viewPart)
        {
            if (TryGetVirtualViewPart(viewContainer, viewPartKey, out var virtualView))
            {
                viewPart = virtualView;
                return true;
            }

            viewPart = default;
            return false;
        }

        public void BindEntityToViewPart(Entity entity, IViewContainer viewContainer, ViewPartKey key)
        {
            if (!TryGetVirtualViewPart(viewContainer, key, out var partView))
                return;

            // current parent will be defined entity, instead of base view entity, 
            // however entity still be counted in containers list
            _parents.Set(partView.Entity, new(entity));
        }

        private bool TryGetVirtualViewPart(IViewContainer viewContainer, ViewPartKey viewPartKey, out VirtualView viewPart)
        {
            var container = viewContainer as VirtualViewContainer;
            foreach (var partEntity in container.Parts)
            {
                var viewPartKeyComponent = _viewPartKeys.Get(partEntity, out var exists);
                if (exists && viewPartKeyComponent.Value == viewPartKey)
                {
                    viewPart = new VirtualView(partEntity, _virtualViews.Get(partEntity));
                    return true;
                }
            }

            viewPart = default;
            return false;
        }

        public void ChangeFactionColor(Entity entity, IViewContainer viewContainer, Color color)
        {
            var container = viewContainer as VirtualViewContainer;
            var colouredMaterialId = _colouredMaterialsDepot.GetColouredMaterialId(ColouredMaterialType.FactionColour, color);
            
            foreach (var viewEntity in container.Parts)
            {
                if (!_colorTags.Has(viewEntity))
                    continue;
                ref var viewComponent = ref _virtualViews.Get(viewEntity);
                viewComponent.MaterialId = colouredMaterialId;
            }
        }

        public void RegisterOneShotViewContainer(Entity entity, IViewContainer viewContainer)
        {
            throw new System.NotImplementedException();
        }

        bool ISpecifiedViewContainerHandler.TryGetView<T>(Entity entity, IViewContainer viewContainer, out T view)
        {
            throw new System.NotImplementedException();
        }

        public void OnFinalViewApplied(Entity entity, IViewContainer view)
        {
            var container = view as VirtualViewContainer;
            foreach (var viewEntity in container.Parts)
            {
                _finalViewFunctionalApplier.CheckVirtualViewAndApply(entity, viewEntity);
            }
            _playerAffinityChangedTags.Set(entity);
        }

        public void ConnectViewToContainer(Entity parentEntity, IViewContainer container, IConnectableViewPart viewPart, float3 localPos, quaternion localRot)
        {
            if (viewPart is IMonoView monoView)
            {
                var connectionEntity = _world.CreateEntity();
                _parents.Set(connectionEntity, new(parentEntity));
                _transformAspectHandler.InitializePositionAndRotationComponents(connectionEntity);
                _transformAspectHandler.SetLocalTransform(connectionEntity, localPos, localRot);
                
                _viewSyncApplier.Apply(connectionEntity, monoView, applyViewPosition: false, finalViewApplicationRequired: false);
                _viewPartConnectionApplier.ConnectToEntity(connectionEntity, viewPart);
                SyncComponentsCommand.Execute(connectionEntity, parentEntity, _viewContainers);
            }
            else
            {
                throw new System.NotImplementedException();
            }
            
        }

        public void DisconnectAllViews(Entity entity, IViewContainer container)
        {
            _viewPartConnectionApplier.DisconnectAllParts(entity);
        }
    }
}
