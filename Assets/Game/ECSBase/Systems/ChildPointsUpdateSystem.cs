using System.Collections.Generic;
using Scellecs.Morpeh;
using VContainer;
using Unity.IL2CPP.CompilerServices;
using Unity.Collections;
using Scellecs.Morpeh.Native;
using Unity.Mathematics;
using Unity.Jobs;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class ChildPointsUpdateSystem : ISystem 
    {
        public World World { get; set;}
        private Filter _filter;

        private Stash<ParentEntityComponent> _parents;
        private Stash<TriangularPosComponent> _triangularPositions;
        private Stash<HexCoordComponent> _hexCoords;
        private Stash<LocalPositionComponent> _localPositions;
        private Stash<LocalRotationComponent> _localRotations;
        private Stash<PositionComponent> _positions;
        private Stash<RotationComponent> _rotations;
        private Stash<TransformDepthComponent> _depths;

        public void OnAwake() 
        {
            _parents = World.GetStash<ParentEntityComponent>();
            _triangularPositions = World.GetStash<TriangularPosComponent>();
            _hexCoords = World.GetStash<HexCoordComponent>();
            _localPositions = World.GetStash<LocalPositionComponent>();
            _localRotations = World.GetStash<LocalRotationComponent>();
            _positions = World.GetStash<PositionComponent>();
            _rotations = World.GetStash<RotationComponent>();

            _depths = World.GetStash<TransformDepthComponent>();

            _filter = World.Filter
                .With<TransformDepthComponent>()
                .With<ParentEntityComponent>()
                .Without<EntityDisposeTag>()
                .Build();
        }

        public void OnUpdate(float deltaTime) 
        {
            var nativeFilter = _filter.AsNative();
            var jobPreset = new ChildPointEntityParallelUpdateJob()
            {
                LevelFilter = nativeFilter,
                HexCoords = _hexCoords.AsNative(),
                LocalPositions = _localPositions.AsNative(),
                LocalRotations = _localRotations.AsNative(),
                ParentStash = _parents.AsNative(),
                Positions = _positions.AsNative(),
                Rotations = _rotations.AsNative(),
                TriangularPositions = _triangularPositions.AsNative(),
                TransformDepth = _depths.AsNative(),

                HandlingDepth = 0
            };

            // IMPORTANT: DO NOT USE Schedule.ByRef - preset will be reused
            var prevJobHandle = jobPreset.Schedule(nativeFilter.length, 64, World.JobHandle);

            // calculate while depth 0 is already executing
            var maxDepth = 0;
            for (var i = 0; i < nativeFilter.length; i++)
            {
                maxDepth = math.max(maxDepth, _depths.Get(nativeFilter[i]).Value);
            }
            if (maxDepth > 0)
            {
                for (var i = 1; i < maxDepth+1; i++)
                {
                    jobPreset.HandlingDepth = i;
                    prevJobHandle = jobPreset.Schedule(nativeFilter.length, 64, prevJobHandle);
                }
            }


#if MORPEH_JOB_TRACKING
            UnityEngine.Debug.Log("Child point entity update job");
#endif
        }

        public void Dispose() 
        {
        }
    }
}