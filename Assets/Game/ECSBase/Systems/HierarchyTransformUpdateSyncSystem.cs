using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.IL2CPP.CompilerServices;
using Unity.Jobs;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class HierarchyTransformUpdateSyncSystem : ISystem
    {
        public World World { get; set;  }
        private Filter _childFilter;
        private Stash<ParentEntityComponent> _parentStash;
        private Stash<TransformUpdateComponent> _updatesStash;

        public void Dispose() { }

        public void OnAwake()
        {
            _childFilter = World.Filter
            .With<ParentEntityComponent>()
            .With<TransformUpdateComponent>()
            .Build();

            _parentStash = World.GetStash<ParentEntityComponent>();
            _updatesStash = World.GetStash<TransformUpdateComponent>();
        }

        public void OnUpdate(float deltaTime)
        {
            if (_childFilter.IsEmpty())
                return;

            var nativeFilter = _childFilter.AsNative();
            var job = new SyncTransformUpdateHierarchyJob
            {
                ChildEntitiesFilter = nativeFilter,
                Parents = _parentStash.AsNative(),
                TransformUpdates = _updatesStash.AsNative()
            };

            World.JobHandle = job.Schedule(nativeFilter.length, 64, World.JobHandle);
#if MORPEH_JOB_TRACKING
            UnityEngine.Debug.Log("SyncTransformUpdateHierarchyJob");
#endif
        }
    }
}