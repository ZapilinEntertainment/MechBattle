using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.IL2CPP.CompilerServices;
using Unity.Jobs;
using VContainer;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class VisibilityLimitCheckSystem : ISystem 
    {
        public World World { get; set;}
        private Filter _filter;
        private Stash<VirtualViewComponent> _virtualViews;
        private Stash<ViewVisibilityStateComponent> _visibilities;
        private Stash<PositionComponent> _positions;
        private readonly CameraController _cameraController;

        [Inject]
        public VisibilityLimitCheckSystem(CameraController cameraController)
        {
            _cameraController = cameraController;
        }

        public void OnAwake() 
        {
            _filter = World.Filter
                .With<VirtualViewComponent>()
                .With<ViewVisibilityStateComponent>()
                .Without<EntityDisposeTag>()
                .Build();

            _virtualViews = World.GetStash<VirtualViewComponent>();
            _visibilities = World.GetStash<ViewVisibilityStateComponent>();
            _positions = World.GetStash<PositionComponent>();
        }

        public void OnUpdate(float deltaTime) 
        {
            if (_filter.IsEmpty())
                return;

            var cameraPosition = _cameraController.Camera.transform.position;
            var nativeFilter = _filter.AsNative();
            var job = new VisibilityLimitCheckJob()
            {
                CameraPosition = cameraPosition,
                Filter = nativeFilter,
                Positions = _positions.AsNative(),
                VirtualViews = _virtualViews.AsNative(),
                Visibilities = _visibilities.AsNative()
            };
            World.JobHandle = job.Schedule(nativeFilter.length, 64, World.JobHandle);
        }

        public void Dispose() { }
    }
}