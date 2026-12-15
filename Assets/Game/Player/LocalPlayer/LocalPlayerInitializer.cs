using Scellecs.Morpeh;
using VContainer;
using VContainer.Unity;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    public class LocalPlayerInitializer : EntityComponentTrackerBase<ControlledVehicleComponent>, IInitializable
    {
        private readonly SceneFlagsManager _sceneFlags;
        private readonly LifetimeTrackingManager _lifetimeTrackingManager;
        private readonly Stash<ViewLoadRequestComponent> _viewLoadRequests;
        private readonly WorkersFactory _workersFactory;

        private readonly LevelSettingsObject _levelSettings;
        private readonly FactionHandler _factionHandler;
        private readonly MechCreateRequestsFactory _mechCreateRequestsFactory;
        private readonly PlayerConfigsList _playerConfigsList;
        private Entity _vehicleEntity;

        [Inject]
        public LocalPlayerInitializer(
            World world, 
            SceneFlagsManager sceneFlags, 
            LifetimeTrackingManager lifetimeTrackingManager,
            WorkersFactory workersFactory,

            LevelSettingsObject levelObject,
            FactionHandler factionHandler,
            MechCreateRequestsFactory mechCreateRequestsFactory,
            PlayerConfigsList playerConfigsList) : base(world)
        {
            _sceneFlags = sceneFlags;
            _lifetimeTrackingManager = lifetimeTrackingManager;
            _workersFactory = workersFactory;

            _factionHandler = factionHandler;
            _levelSettings = levelObject;
            _mechCreateRequestsFactory = mechCreateRequestsFactory;

            _playerConfigsList = playerConfigsList;

            _viewLoadRequests = world.GetStash<ViewLoadRequestComponent>();
        }

        public void Initialize()
        {
            var localPlayerSpawn = _levelSettings.GetSpawnPoint(_playerConfigsList.LocalPlayerKey).ToRigidTransform();
            var localPlayerEntity = _factionHandler.GetLocalPlayerEntity();

            // create mech for player
            _mechCreateRequestsFactory.CreateRequest(new(_factionHandler.GetLocalPlayerKey(), localPlayerSpawn.pos, localPlayerSpawn.rot, directControl: true));

            // wait until player have controls over mech
            StartTracking(localPlayerEntity);
        }

        protected override bool IsStashConditionMatch()
        {
            var controlledVehicleComponent = Stash.Get(Entity, out var haveControlledEntity);
            if (!haveControlledEntity)
                return false;

            _vehicleEntity = controlledVehicleComponent.Entity;
            return !_viewLoadRequests.Has(_vehicleEntity);
        }

        protected override void OnConditionMatched()
        {
            var vehicleAssignedFlag = new LocalPlayerVehicleAssignedFlag(Entity, _vehicleEntity);
            _lifetimeTrackingManager.AddToEntityLifetime(Entity, _sceneFlags.AddTemporalFlag(vehicleAssignedFlag));

            _workersFactory
                .AddWorkerToEntity<MechHeadRotationWorker>(_vehicleEntity)
                .Start();
        }
    }
}
