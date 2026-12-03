using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.IL2CPP.CompilerServices;
using Unity.Jobs;
using VContainer;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class CollidersActivityRecalculationSystem : ISystem 
    {
        public World World { get; set;}
        private Filter _filter;
        private Stash<PositionComponent> _worldPositions;
        private Stash<ColliderActivityStatusComponent> _colliderActivities;
        private Stash<ColliderActivityRangeComponent> _colliderRanges;
        private readonly CameraController _cameraController;

        [Inject]
        public CollidersActivityRecalculationSystem(CameraController cameraController)
        {
            _cameraController = cameraController;
        }

        public void OnAwake() 
        {
            _filter = World.Filter
                .With<ColliderActivityRangeComponent>()
                .With<PositionComponent>()
                .With<ColliderActivityStatusComponent>()
                .Build();

            _worldPositions = World.GetStash<PositionComponent>();
            _colliderActivities = World.GetStash<ColliderActivityStatusComponent>();
            _colliderRanges = World.GetStash<ColliderActivityRangeComponent>();
        }

        public void OnUpdate(float deltaTime) 
        {
            if (_filter.IsEmpty())
                return;

            var filter = _filter.AsNative();
            var job = new ColliderActivityRecalculationJob()
            {
                Filter = filter,
                ActivityRange = _colliderRanges.AsNative(),
                ActivityStatus = _colliderActivities.AsNative(),
                Positions = _worldPositions.AsNative(),
                CameraPosition = _cameraController.CameraPosition,
            };
            World.JobHandle = job.Schedule(filter.length, 64, World.JobHandle);
        }

        public void Dispose() { }
    }
}