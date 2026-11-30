using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using System.Collections.Generic;
using Unity.Collections;
using Unity.IL2CPP.CompilerServices;
using Unity.Jobs;
using VContainer;
using ZE.MechBattle.Navigation;
using ZE.Utils;

namespace ZE.MechBattle.Ecs {

    public interface IMovementMapUpdateData
    {
        void ApplyActualMovementData();
    }

    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class MovementMapUpdateSystem : PausableSystem, IMovementMapUpdateData
    {
        private Filter _movementProjectionsFilter;
        private Filter _occupationCellsFilter;
        private Filter _blockedCellsFilter;
        private Filter _cellsFilter;

        private Stash<MovementCollisionAvoidanceComponent> _avoidanceComponents;
        private Stash<PositionComponent> _positionComponents;
        private Stash<NextPositionComponent> _nextPositionComponents;
        private Stash<TriangularPosComponent> _triangularPosComponents;
        private Stash<CellPassabilityBlockComponent> _cellBlocks;

        private Stash<CellEntityComponent> _cellEntities;
        private Stash<CellMovementDensityComponent> _movementDensity;

        private Stash<CellMovementDataComponent> _movementData;

        private NativeParallelHashMap<IntTriangularPos, Entity> _cellsMap = new (1024, Allocator.Persistent);
        private NativeHashMap<Entity, CellMovementData> _movementMap = new(1024, Allocator.Persistent);

        private struct FrameNativeCollections
        {
            public NativeFilter CellsFilter;

            public NativeParallelHashMap<IntTriangularPos, Entity>.ReadOnly CellsReader;

            public NativeStash<MovementCollisionAvoidanceComponent> Avoidances;
            public NativeStash<TriangularPosComponent> TriangularPositions;
            public NativeStash<PositionComponent> WorldPositions;
            public NativeStash<NextPositionComponent> NextPositions;
            public NativeStash<CellEntityComponent> CellEntities;
        }
      

        [Inject]
        public MovementMapUpdateSystem(SceneFlagsManager flags) : base(flags)
        {
        }

        public override void OnAwake()
        {
            _blockedCellsFilter = World.Filter
                .With<CellEntityComponent>()
                .With<CellPassabilityBlockComponent>()
                .Build();

            _movementProjectionsFilter = World.Filter
                .With<MovementCollisionAvoidanceComponent>()
                .With<NextPositionComponent>()
                .Build();

            _occupationCellsFilter = World.Filter.With<MovementCollisionAvoidanceComponent>().Build();

            _cellsFilter = World.Filter.With<CellEntityComponent>().Build();

            _avoidanceComponents = World.GetStash<MovementCollisionAvoidanceComponent>();
            _triangularPosComponents = World.GetStash<TriangularPosComponent>();
            _nextPositionComponents = World.GetStash<NextPositionComponent>();
            _positionComponents = World.GetStash<PositionComponent>();
            _cellBlocks = World.GetStash<CellPassabilityBlockComponent>();

            _cellEntities = World.GetStash<CellEntityComponent>();
            _movementDensity = World.GetStash<CellMovementDensityComponent>();

            _movementData = World.GetStash<CellMovementDataComponent>();
        }

        public override void OnUpdate(float deltaTime)
        {
            if (IsPaused)
                return;

            // note: parallel jobs not possible - we're reading and writing from new movement map
            // however cells map is preparing in parallel mode, so it is parallelHashMap

            var frameCollections = PrepareNativeCollections();
            var prepareJobHandle = PrepareCellsMap(World.JobHandle, frameCollections);
            var blockJobHandle = ApplyBlockedCells(prepareJobHandle, frameCollections);
            var occupyJobHandle = OccupyMovementCells(blockJobHandle, frameCollections);
            var calculateProjectionsHandle = CalculateMovementProjections(occupyJobHandle, frameCollections);
            var calculateDensityHandle = CalculateMovementDensity(calculateProjectionsHandle, frameCollections);

            World.JobHandle = calculateDensityHandle;

#if MORPEH_JOB_TRACKING
            UnityEngine.Debug.Log("Movement Map Update Jobs");
#endif
        }

        protected override void InternalDispose()
        {
            base.InternalDispose();
            _cellsMap.Dispose();
            _movementMap.Dispose();
        }

        private FrameNativeCollections PrepareNativeCollections()
        {
            var cellsFilter = _cellsFilter.AsNative();
            _cellsMap = ExtendNativeCollectionCommand.Execute(_cellsMap, cellsFilter.length, Allocator.Persistent);
            _movementMap = ExtendNativeCollectionCommand.Execute(_movementMap, cellsFilter.length, Allocator.Persistent);

            return new()
            {
                CellsFilter = cellsFilter,
                CellsReader = _cellsMap.AsReadOnly(),

                Avoidances = _avoidanceComponents.AsNative(),
                NextPositions = _nextPositionComponents.AsNative(),
                TriangularPositions = _triangularPosComponents.AsNative(),
                WorldPositions = _positionComponents.AsNative(),
                CellEntities = _cellEntities.AsNative()
            };
        }

        private JobHandle PrepareCellsMap(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var filter = collections.CellsFilter;
            var prepareJob = new PrepareCellsMapJob()
            {
                CellComponents = collections.CellEntities,
                CellsFilter = filter,
                MapWriter = _cellsMap.AsParallelWriter()
            };
            return prepareJob.Schedule(filter.length, 64, prevJobHandle);
        }

        private JobHandle ApplyBlockedCells(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var filter = _blockedCellsFilter.AsNative();    

            var job = new ApplyCellBlocksJob()
            {
                ActualMovementMap = _movementMap,
                BlockedCellsFilter = filter,
                CellBlocks = _cellBlocks.AsNative(),
            };
            return job.Schedule(prevJobHandle);
        }

        private JobHandle OccupyMovementCells(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var filter = _occupationCellsFilter.AsNative();
            var job = new CalculateOccupationCellsJob()
            {
                OccupationCellsFilter = filter,

                ActualMovementMap = _movementMap,               
                CellsMap = collections.CellsReader,             

                Avoidances = collections.Avoidances,
                NextPositions = collections.NextPositions,
                TriangularPositions = collections.TriangularPositions,
                WorldPositions = collections.WorldPositions
            };
            return job.Schedule(prevJobHandle);
        }

        private JobHandle CalculateMovementProjections(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var filter = _movementProjectionsFilter.AsNative();
            var job = new MovementProjectionsWriteJob()
            {
                MovementProjectionsFilter = filter,

                ActualMovementMap = _movementMap,
                CellsMap = collections.CellsReader,

                Avoidances = collections.Avoidances,
                NextPositions = collections.NextPositions,
                TriangularPositions = collections.TriangularPositions,
                WorldPositions = collections.WorldPositions
            };
            return job.Schedule(prevJobHandle);
        }

        private JobHandle CalculateMovementDensity(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var updateJob = new MovementDensityUpdateJob()
            {
                Filter = collections.CellsFilter,
                CellsMap = collections.CellsReader,
                ActualMovementMap = _movementMap.AsReadOnly(),
                MovementDensity = _movementDensity.AsNative(),
                Cells = collections.CellEntities
            };
            return updateJob.Schedule(prevJobHandle);
        }

        // will be done after job executions (called from later system, but realized here for not sharing native data)
        public void ApplyActualMovementData()
        {
            _movementData.RemoveAll();
            foreach (var kvp in _movementMap)
            {
                _movementData.Add(kvp.Key, new(kvp.Value));
            }
        }

        //public override void OnUpdate(float deltaTime)
        //{
        //    if (IsPaused)
        //        return;

        //    _movementCells.Clear();

        //    // blocked cells:
        //    foreach (var cellEntity in _blockedCellsFilter)
        //    {
        //        var blockComponent = _cellBlocks.Get(cellEntity);
        //        _movementCells.ApplyCellBlock(cellEntity, blockComponent.PrimaryOccupationEntity);
        //    }

        //    // current occupation cells
        //    foreach (var entity in _occupationCellsFilter)
        //    {
        //        var avoidanceComponent = _avoidanceComponents.Get(entity);
        //        var currentTripos = _triangularPosComponents.Get(entity).Value;
        //        var worldPos = _positionComponents.Get(entity).Value;

        //        var nextPosComponent = _nextPositionComponents.Get(entity, out var haveNextPos);
        //        float2 moveDir;
        //        if (haveNextPos)
        //        {
        //            var nextPos = nextPosComponent.WorldPosXZ;
        //            moveDir = nextPos - worldPos.xz;
        //        }
        //        else
        //        {
        //            moveDir = float2.zero;
        //        }

        //        if (avoidanceComponent.RadiusInUnits == 0f)
        //        {
        //            var currentCellData = new CellMovementData(
        //           entity,
        //           avoidanceComponent.Priority,
        //           moveDir,
        //           projectionIndex: 0,
        //           occupationLevelFlags: avoidanceComponent.OccupationFlags);

        //            _movementCells.TryWriteCell(currentTripos, currentCellData);
        //        }
        //        else
        //        {
        //            AffectedTrianglesCalculator.CalculateRoundAffectedTrianglesManaged(_resultsOperator, worldPos, avoidanceComponent.RadiusInUnits, _map.TriangleHeight);

        //            foreach (var tripos in _resultsOperator.List)
        //            {
        //                var cellData = new CellMovementData(
        //                   entity,
        //                   avoidanceComponent.Priority,
        //                   moveDir,
        //                   projectionIndex: TriangularMath.CalculateDistance(tripos, currentTripos),
        //                   occupationLevelFlags: avoidanceComponent.OccupationFlags);
        //                _movementCells.TryWriteCell(tripos, cellData);
        //            }
        //            _resultsOperator.Clear();
        //        }

        //    }

        //    // move cells

        //    foreach (var entity in _movementProjectionsFilter)
        //    {
        //        var avoidanceComponent = _avoidanceComponents.Get(entity);
        //        var currentTripos = _triangularPosComponents.Get(entity).Value;
        //        var pos = _positionComponents.Get(entity).Value.xz;

        //        var nextPosComponent = _nextPositionComponents.Get(entity);
        //        var nextPos = nextPosComponent.WorldPosXZ;
        //        var moveDir = nextPos - pos;

        //        var nextTripos = nextPosComponent.Tripos;
        //        if (nextTripos != currentTripos)
        //        {
        //            // NOTE: count only on 1 neighbour triangle cell, will not work for very fast objects
        //            var nextCellData = new CellMovementData(
        //                entity,
        //                avoidanceComponent.Priority,
        //                moveDir,
        //                projectionIndex: 1,
        //                occupationLevelFlags: avoidanceComponent.OccupationFlags);

        //            _movementCells.TryWriteCell(nextTripos, nextCellData);
        //        }
        //    }
        //    //UnityEngine.Debug.Log($"-------");
        //}
    }
}