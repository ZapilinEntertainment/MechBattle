using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.IL2CPP.CompilerServices;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine.Jobs;
using VContainer;
using ZE.Utils;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class TransformsSyncSystem : ILateSystem 
    {
        public World World { get; set;}
        private Filter _filter;
        private Stash<TransformComponent> _transforms;
        private Stash<PositionComponent> _positions;
        private Stash<RotationComponent> _rotation;
        private Stash<TransformUpdateComponent> _updateComponents;

        private NativeArray<int> _transformDataIndices;
        private readonly NativeList<RigidTransform> _transformPoints;

        private readonly TransformAccessManager _transformAccessManager;

        [Inject]
        public TransformsSyncSystem(TransformAccessManager transformAccessManager)
        {
            _transformAccessManager = transformAccessManager;
            _transformPoints = new(1024, Allocator.Persistent);
        }

        public void OnAwake() 
        {
            _filter = World.Filter
                .With<TransformComponent>()
                .With<TransformUpdateComponent>()
                .Without<EntityDisposeTag>()
                .Build();

            _transforms = World.GetStash<TransformComponent>();
            _positions = World.GetStash<PositionComponent>();
            _rotation = World.GetStash<RotationComponent>();
            _updateComponents = World.GetStash<TransformUpdateComponent>();
        }

        public void OnUpdate(float deltaTime) 
        {
            if (_filter.IsEmpty())
                return;

            // prepare data arrays
            var transformAccessArray = _transformAccessManager.TransformsArray;
            var transformAccessLength = transformAccessArray.length;
            _transformDataIndices = ExtendNativeCollectionCommand.ExecuteIfNeeded(_transformDataIndices, transformAccessLength, Allocator.Persistent);
            for (var i = 0; i < transformAccessLength; i++)
            {
                _transformDataIndices[i] = -1;
            }
            _transformPoints.Clear();

            // read data from actual entities
            var keysMap = _transformAccessManager.KeysMap;
            var nextWriteIndex = 0;
            foreach (var entity in _filter)
            {
                ref var updateComponent = ref _updateComponents.Get(entity);
                if (!updateComponent.UpdateRequired)
                    continue;

                var key = _transforms.Get(entity).Key;
                if (keysMap.TryGetValue(key, out var transformIndex))
                {
                    _transformDataIndices[transformIndex] = nextWriteIndex;
                    _transformPoints.Add(new(_rotation.Get(entity).Value, _positions.Get(entity).Value));
                    nextWriteIndex++;
                }
#if UNITY_EDITOR
                else
                {
                    UnityEngine.Debug.LogWarning($"transform key {key} not found");
                }
#endif

                updateComponent.UpdateRequired = false;
            }
            var syncJob = new TransformSyncParallelJob()
            {
                IndicesArray = _transformDataIndices,
                DataArray = _transformPoints.AsArray()
            };
            World.JobHandle = syncJob.ScheduleByRef(_transformAccessManager.TransformsArray);
#if MORPEH_JOB_TRACKING
            UnityEngine.Debug.Log("transform sync job");
#endif
        }

        public void Dispose()
        {
            _transformDataIndices.Dispose();
            _transformPoints.Dispose();
        }

        [BurstCompile]
        private struct TransformSyncParallelJob : IJobParallelForTransform
        {
            [ReadOnly] public NativeArray<int> IndicesArray;
            [ReadOnly] public NativeArray<RigidTransform> DataArray;

            public void Execute(int index, TransformAccess transform)
            {
                var dataIndex = IndicesArray[index];
                if (dataIndex == -1)
                    return;

                var data = DataArray[dataIndex];
                transform.SetPositionAndRotation(data.pos, data.rot);
            }
        }
    }
}