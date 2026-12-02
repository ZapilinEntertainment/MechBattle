using Scellecs.Morpeh;
using Unity.Mathematics;
using UnityEngine;
using VContainer;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.Views
{
    public class DelayedMonoViewContainerHandler : ISpecifiedViewContainerHandler
    {
        public ViewMode ViewMode => ViewMode.DelayedMono;
        private readonly ViewSynchronizationApplier _viewSyncApplier;
        private readonly ColouredMaterialsDepot _colouredMaterialsDepot;
        private readonly FinalViewFunctionalApplier _finalViewFunctionalApplier;
        private readonly ViewPartsConnectionApplier _viewPartsConnectionsApplier;
        private readonly Stash<FinalViewApplicationRequiredTag> _finalApplicationTags;


        [Inject]
        public DelayedMonoViewContainerHandler(
            ViewSynchronizationApplier viewSynchronizationApplier,
            ColouredMaterialsDepot colouredMaterialsDepot,
            FinalViewFunctionalApplier finalViewFunctionalApplier,
            World world,
            ViewPartsConnectionApplier viewPartsConnectionsApplier)
        {
            _viewSyncApplier = viewSynchronizationApplier;
            _colouredMaterialsDepot = colouredMaterialsDepot;
            _finalViewFunctionalApplier = finalViewFunctionalApplier;
            _viewPartsConnectionsApplier = viewPartsConnectionsApplier;

            _finalApplicationTags = world.GetStash<FinalViewApplicationRequiredTag>();
        }

        public bool TryGetViewPart(IViewContainer viewContainer, ViewPartKey viewPartKey, out IView viewPart)
        {
            var monoContainer = viewContainer as MonoViewContainer;
            if (monoContainer.ContainedView is IComplexView complexView && complexView.TryGetPartView(viewPartKey, out viewPart))
            {
                return true;
            }

            viewPart = default;
            return false;
        }

        public void AddViewIntoContainer(ISpecifiedViewContainerHandler.ViewAdditionProtocol protocol)
        {
            var monoView = protocol.View as IMonoView;
            var monoContainer = protocol.ViewContainer as MonoViewContainer;
            monoContainer.AddContainedView(monoView);

            monoView.SetParent(monoContainer.transform);
            monoView.Transform.localPosition = protocol.LocalPos;
            monoView.Transform.localRotation = protocol.LocalRot;

            _finalApplicationTags.Set(protocol.ViewEntity);
        }

        public void BindEntityToViewPart(Entity entity, IViewContainer viewContainer, ViewPartKey key)
        {
            var monoContainer = viewContainer as MonoViewContainer;
            if (monoContainer.ContainedView is IComplexView complexView
                && complexView.TryGetPartView(key, out var partView)
                && partView is IMonoView monoView)
            {
                _viewSyncApplier.Apply(entity, monoView, applyViewPosition: false, finalViewApplicationRequired: false);
            }
            else
            {
                UnityEngine.Debug.LogError($"cannot bind entity {entity.Id} to part key {key}");
            }
        }

        public void ChangeFactionColor(Entity entity, IViewContainer viewContainer, Color color)
        {
            if ((viewContainer as MonoViewContainer).ContainedView is IFactionableView factionableView)
            {
                var material = _colouredMaterialsDepot.GetColouredMaterial(ColouredMaterialType.FactionColour, color);
                factionableView.ApplyFactionMaterial(material);
            }
        }

        public void RegisterOneShotViewContainer(Entity entity, IViewContainer viewContainer)
        {
            throw new System.NotImplementedException();
        }

        bool ISpecifiedViewContainerHandler.TryGetView<T>(Entity entity, IViewContainer viewContainer, out T view)
        {
            if (viewContainer is MonoViewContainer monoViewContainer && monoViewContainer.ContainedView is T suitableView)
            {
                view = suitableView;
                return true;
            }

            view = default;
            return false;
        }

        public void OnFinalViewApplied(Entity entity, IViewContainer view)
        {
            _finalViewFunctionalApplier.CheckMonoViewAndApply(entity, (view as MonoViewContainer).ContainedView);
        }

        public void ConnectViewToContainer(Entity entity, IViewContainer container, IConnectableViewPart viewPart, float3 localPos, quaternion localRot)
        {
            var monoContainer = container as MonoViewContainer;
            _viewPartsConnectionsApplier.ConnectToMonoContainer(monoContainer, viewPart, localPos, localRot, entity);
        }

        public void DisconnectAllViews(Entity entity, IViewContainer container)
        {
            _viewPartsConnectionsApplier.DisconnectAllParts(container as MonoViewContainer);
        }
    }
}
