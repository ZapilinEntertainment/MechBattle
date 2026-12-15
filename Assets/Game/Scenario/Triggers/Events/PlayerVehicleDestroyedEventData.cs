using Scellecs.Morpeh;
using System;
using VContainer;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.Scenario
{
    [Serializable]
    internal class PlayerVehicleDestroyedEventData : ITriggerEventData
    {
        public ITriggerEvent Instantiate(TriggerConstructionProtocol protocol, IObjectResolver resolver) =>
            new PlayerVehicleDestroyedEventTrigger(
                resolver.Resolve<World>(), 
                resolver.Resolve<IPlayersList>().GetPlayerEntity(protocol.PlayerKey));
    }

    internal class PlayerVehicleDestroyedEventTrigger : ITriggerEvent
    {
        public bool IsInvoked
        {
            get
            {
                if (_world.IsDisposed(_playerEntity))
                    return true;

                var controlledVehicle = _controlledVehicles.Get(_playerEntity, out var haveVehicle);
                if (!haveVehicle)
                    return false;

                return _world.IsDisposed(controlledVehicle.Entity);
            }
        }
        private readonly Entity _playerEntity;
        private readonly World _world;
        private readonly Stash<ControlledVehicleComponent> _controlledVehicles;

        public PlayerVehicleDestroyedEventTrigger(World world, Entity playerEntity)
        {
            _world = world;
            _playerEntity = playerEntity;
            _controlledVehicles = _world.GetStash<ControlledVehicleComponent>();
        }

        public void Dispose() { }
        public void Start() { }
        public void Stop() { }
    }
}
