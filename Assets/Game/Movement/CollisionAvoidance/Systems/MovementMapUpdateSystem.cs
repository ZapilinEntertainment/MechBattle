using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using System.Collections.Generic;
using Unity.Collections;
using Unity.IL2CPP.CompilerServices;
using Unity.Jobs;
using Unity.Mathematics;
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
        private Filter _collisionAvoidanceFilter;

        private Stash<MovementCollisionAvoidanceComponent> _avoidanceComponents;
        private Stash<PositionComponent> _positionComponents;
        private Stash<NextPositionComponent> _nextPositionComponents;
        private Stash<TriangularPosComponent> _triangularPosComponents;
        private Stash<CellPassabilityBlockComponent> _cellBlocks;

        private Stash<CellEntityComponent> _cellEntities;
        private Stash<CellMovementDensityComponent> _movementDensity;

        private Stash<CellMovementDataComponent> _movementData;

        private Stash<WaypointMoveTargetComponent> _waypointTargets;

        private NativeArray<CollisionAvoidanceCalculationJob.ResultStruct> _collisionAvoidancesResults;
        private NativeHashMap<IntTriangularPos, CellMovementData> _movementMap = new(1024, Allocator.Persistent);
        private NativeHashMap<IntTriangularPos, float> _movementDensityMap = new(1024, Allocator.Persistent);
        private NativeParallelHashMap<IntTriangularPos, Entity> _cellsMap = new(1024, Allocator.Persistent);
        private NativeList<PrepareApplicationCellsJob<CellMovementData>.Result> _movementDataApplyResults;
        private NativeList<PrepareApplicationCellsJob<float>.Result> _densityDataApplyResults;

        private readonly IEntitiesNavigationMap _navigationMap;

        private struct FrameNativeCollections
        {
            public NativeFilter CellsFilter;
            public NativeHashMap<IntTriangularPos, CellMovementData>.ReadOnly MapReader;

            public NativeStash<MovementCollisionAvoidanceComponent> Avoidances;
            public NativeStash<TriangularPosComponent> TriangularPositions;
            public NativeStash<PositionComponent> WorldPositions;
            public NativeStash<NextPositionComponent> NextPositions;
            public NativeStash<CellEntityComponent> CellEntities;
        }
      

        [Inject]
        public MovementMapUpdateSystem(SceneFlagsManager flags, IEntitiesNavigationMap navigationMap) : base(flags)
        {
            _navigationMap = navigationMap;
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

            _collisionAvoidanceFilter = World.Filter
                .With<NextPositionComponent>()
                .With<WaypointMoveTargetComponent>()
                .With<MovementCollisionAvoidanceComponent>()
                .Build();

            _avoidanceComponents = World.GetStash<MovementCollisionAvoidanceComponent>();
            _triangularPosComponents = World.GetStash<TriangularPosComponent>();
            _nextPositionComponents = World.GetStash<NextPositionComponent>();
            _positionComponents = World.GetStash<PositionComponent>();
            _cellBlocks = World.GetStash<CellPassabilityBlockComponent>();

            _cellEntities = World.GetStash<CellEntityComponent>();
            _movementDensity = World.GetStash<CellMovementDensityComponent>();

            _movementData = World.GetStash<CellMovementDataComponent>();

            _waypointTargets = World.GetStash<WaypointMoveTargetComponent>();
        }

        public override void OnUpdate(float deltaTime)
        {
            if (IsPaused)
                return;

            // note: parallel jobs not possible - we're reading and writing from new movement map
            // however cells map is preparing in parallel mode, so it is parallelHashMap

            var frameCollections = PrepareNativeCollections();
            var blockJobHandle = ApplyBlockedCells(World.JobHandle, frameCollections);
            var occupyJobHandle = DrawMovementCells(blockJobHandle, frameCollections); // projections index = 0 (real cell where entity stands)
            var calculateProjectionsHandle = DrawMovementProjections(occupyJobHandle, frameCollections); // projections index = 1 (cell where entity is going to move)
            var collisionAvoidanceHandle = CalculateCollisionAvoidance(calculateProjectionsHandle, frameCollections); // prepare data for initial avoidance logic
            var calculateDensityHandle = CalculateMovementDensity(collisionAvoidanceHandle, frameCollections); // calculate map for flow avoidance logic

            var cellMapHandle = PrepareCellsMapData(World.JobHandle, frameCollections);
            var calculationHandle = JobHandle.CombineDependencies(calculateDensityHandle, cellMapHandle);

            // prepare applications data (make adding new components faster: 4.6 ms -> 2.49 ms on application)
            var movementApplyJobHandle = PrepareMovementMapApplicationData(calculationHandle);
            var densityApplyJobHandle = PrepareDensityMapApplicationData(calculationHandle);

            World.JobHandle = JobHandle.CombineDependencies(movementApplyJobHandle, densityApplyJobHandle);

#if MORPEH_JOB_TRACKING
            UnityEngine.Debug.Log("Movement Map Update Jobs");
#endif
        }

        protected override void InternalDispose()
        {
            base.InternalDispose();

            _movementMap.Dispose();
            _collisionAvoidancesResults.Dispose();
            _movementDensityMap.Dispose();
            _cellsMap.Dispose();

            _densityDataApplyResults.Dispose();
            _movementDataApplyResults.Dispose();
        }

        private FrameNativeCollections PrepareNativeCollections()
        {
            var cellsFilter = _cellsFilter.AsNative();

            // note: there is actually a chance of overflow, if map is completely full (because jobs will count occupied cells without map border check)
            _movementMap = ExtendNativeCollectionCommand.Execute(_movementMap, cellsFilter.length, Allocator.Persistent);
            _movementDensityMap = ExtendNativeCollectionCommand.Execute(_movementDensityMap, math.ceilpow2((int)(_movementMap.Capacity * 1.2f)), Allocator.Persistent);
            _collisionAvoidancesResults = ExtendNativeCollectionCommand.ExecuteIfNeeded(_collisionAvoidancesResults, _movementMap.Capacity, Allocator.Persistent);
            _cellsMap = ExtendNativeCollectionCommand.Execute(_cellsMap, cellsFilter.length, Allocator.Persistent);

            _movementDataApplyResults = ExtendNativeCollectionCommand.ExecuteIfNeeded(_movementDataApplyResults, _movementMap.Capacity, Allocator.Persistent);
            _densityDataApplyResults = ExtendNativeCollectionCommand.ExecuteIfNeeded(_densityDataApplyResults, _movementDensityMap.Capacity, Allocator.Persistent);

            return new()
            {
                CellsFilter = cellsFilter,
                MapReader = _movementMap.AsReadOnly(),

                Avoidances = _avoidanceComponents.AsNative(),
                NextPositions = _nextPositionComponents.AsNative(),
                TriangularPositions = _triangularPosComponents.AsNative(),
                WorldPositions = _positionComponents.AsNative(),
                CellEntities = _cellEntities.AsNative()
            };
        }

        private JobHandle ApplyBlockedCells(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var filter = _blockedCellsFilter.AsNative();    

            var job = new ApplyCellBlocksJob()
            {
                ActualMovementMap = _movementMap,
                BlockedCellsFilter = filter,
                CellBlocks = _cellBlocks.AsNative(),
                CellComponents = collections.CellEntities
            };
            return job.Schedule(prevJobHandle);
        }

        private JobHandle DrawMovementCells(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var filter = _occupationCellsFilter.AsNative();
            var job = new DrawMovementOccupationsJob()
            {
                OccupationCellsFilter = filter,           
                MovementMap = _movementMap,
                TriangleHeight = _navigationMap.TriangleHeight,
                Avoidances = collections.Avoidances,
                NextPositions = collections.NextPositions,
                TriangularPositions = collections.TriangularPositions,
                WorldPositions = collections.WorldPositions                
            };
            return job.Schedule(prevJobHandle);
        }

        private JobHandle DrawMovementProjections(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var filter = _movementProjectionsFilter.AsNative();
            var job = new DrawMovementProjectionsJob()
            {
                MovementProjectionsFilter = filter,
                ActualMovementMap = _movementMap,                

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
                ActualMovementMap = collections.MapReader,
                Cells = collections.CellEntities,
                MovementDensityMap = _movementDensityMap
            };
            return updateJob.Schedule(prevJobHandle);
        }

        private JobHandle CalculateCollisionAvoidance(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var filter = _collisionAvoidanceFilter.AsNative();            

            var avoidanceJob = new CollisionAvoidanceCalculationJob()
            {
                NativeFilter = filter,
                Avoidances = collections.Avoidances,
                TriangularPositions = collections.TriangularPositions,
                NextPositions = collections.NextPositions,
                Positions = collections.WorldPositions,
                Waypoints = _waypointTargets.AsNative(),
                InvertedTriangleHeight = _navigationMap.InvertedTriangleHeight,

                MovementMap = _movementMap,
                Results = _collisionAvoidancesResults                
            };
            return avoidanceJob.Schedule(prevJobHandle);
        }

        private JobHandle PrepareCellsMapData(JobHandle prevJobHandle, FrameNativeCollections collections)
        {
            var job = new PrepareCellsMapJob()
            {
                CellComponents = collections.CellEntities,
                CellsFilter = collections.CellsFilter,
                MapWriter = _cellsMap.AsParallelWriter()
            };
            return job.Schedule(collections.CellsFilter.length, 64, World.JobHandle);
        }

        private JobHandle PrepareMovementMapApplicationData(JobHandle prevJobHandle)
        {
            var prepareMovementApplyDataJob = new PrepareApplicationCellsJob<CellMovementData>()
            {
                CellsMap = _cellsMap,
                Data = _movementMap,
                Results = _movementDataApplyResults
            };
            return prepareMovementApplyDataJob.Schedule(prevJobHandle);
        }

        private JobHandle PrepareDensityMapApplicationData(JobHandle prevJobHandle)
        {
            var prepareDensityApplyDataJob = new PrepareApplicationCellsJob<float>()
            {
                CellsMap = _cellsMap,
                Data = _movementDensityMap,
                Results = _densityDataApplyResults
            };
            return prepareDensityApplyDataJob.Schedule(prevJobHandle);
        }

        // will be done after job executions (called from later system, but realized here for not sharing native data)
        public void ApplyActualMovementData()
        {
            _movementData.RemoveAll();
            foreach (var result in _movementDataApplyResults)
            {
                if (result.IsValid)
                    _movementData.Add(result.CellEntity, new(result.Value));
            }

            _movementDensity.RemoveAll();
            foreach (var result in _densityDataApplyResults)
            {
                if (result.IsValid)
                    _movementDensity.Add(result.CellEntity, new(result.Value));
            }

            // плоский массив результатов
            foreach (var result in _collisionAvoidancesResults)
            {
                if (!result.IsValid || World.IsDisposed(result.Entity))
                    continue;

                if (result.RemoveWaypoint)
                    _waypointTargets.Remove(result.Entity);

                _nextPositionComponents.Set(result.Entity, result.NextPositionComponent);
            }
        }
    }
}