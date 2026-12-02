using Scellecs.Morpeh;
using Unity.Mathematics;
using VContainer;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    // why co complicated approach instead of transform.parent =transform ?
    // a) there is possible situation where we need to connect viewless entity to transform, transform to gpu-drawn entities, component to entity and etc
    // b) most of operation object are not defined as mono-objects, but some interfaces instead
    public class ViewPartsConnectionApplier
    {
        private readonly ViewPartConnectionsList _connectionsList;
        private readonly Stash<ViewPartConnectedTag> _viewPartsConnectedTag;
        private readonly Stash<ConnectedPartRegistrationComponent> _registrationConnections;

        [Inject]
        public ViewPartsConnectionApplier(
            World world,
            ViewPartConnectionsList viewPartConnectionsList,
            TransformAccessManager transformAccessManager)
        {
            _connectionsList = viewPartConnectionsList;
            _viewPartsConnectedTag = world.GetStash<ViewPartConnectedTag>();
            _registrationConnections = world.GetStash<ConnectedPartRegistrationComponent>();
        }

        public void ConnectToMonoContainer<ContainerType>(
            ContainerType container, 
            IConnectableViewPart connectableView, 
            float3 localPos, 
            quaternion localRot,
            Entity connectionPointEntity)
            where ContainerType : IMonoView, IViewConnectionsPoint
        {
            var connectableMono = connectableView as IMonoView;
            connectableMono.SetParent(container.Transform);
            connectableMono.Transform.SetLocalPositionAndRotation(localPos, localRot);

            _connectionsList.RegisterConnection(container, connectableView);
            _viewPartsConnectedTag.Set(connectionPointEntity);
        }

        public void ConnectToEntity(Entity connectionPointEntity, IConnectableViewPart viewPart)
        {
            var connectionId = _connectionsList.RegisterConnection(viewPart);
            _registrationConnections.Add(connectionPointEntity, new(connectionId));
            _viewPartsConnectedTag.Add(connectionPointEntity);
        }

        public void DisconnectAllParts(IViewConnectionsPoint viewConnectionsPoint)
        {
            _connectionsList.DisconnectAllAndRemove(viewConnectionsPoint);
        }

        public void DisconnectAllParts(Entity entity)
        {
            var registrationComponent = _registrationConnections.Get(entity, out var registrationExists);
            if (!registrationExists)
                return;

            _connectionsList.DisconnectAndRemove(registrationComponent.RegistrationKey);
        }
    }
}
