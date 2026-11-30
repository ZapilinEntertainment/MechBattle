using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.Collections;
using Unity.IL2CPP.CompilerServices;
using Unity.Jobs;
using Unity.Mathematics;
using VContainer;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class MovementVectorsMapUpdateSystem : PausableSystem 
    {
        private Filter _movementProjectionsFilter;
        private Filter _occupationCellsFilter;
        private Filter _blockedCellsFilter;
        private Stash<MovementCollisionAvoidanceComponent> _avoidanceComponents;
        private Stash<PositionComponent> _positionComponents;
        private Stash<NextPositionComponent> _nextPositionComponents;
        private Stash<TriangularPosComponent> _triangularPosComponents;
        private Stash<CellPassabilityBlockComponent> _cellBlocks;

        private Stash<CellMovementDataComponent> _cellMovementData;

        private readonly IMovementCellsMap _movementCells;
        private readonly INavigationMap _map;
        private readonly IEntitiesNavigationMap _entitiesNavMap;
        private readonly CellResultsListOperator _resultsOperator;
        private readonly NativeHashMap<IntTriangularPos, Entity> _entitiesMap = new (1024, Allocator.Persistent);
      

        [Inject]
        public MovementVectorsMapUpdateSystem(
            SceneFlagsManager flags,
            IMovementCellsMap movementCells,
            INavigationMap map,
            IEntitiesNavigationMap entitiesNavigationMap) : base(flags)
        {
            _movementCells = movementCells;
            _map = map;
            _entitiesNavMap = entitiesNavigationMap;

            _resultsOperator = new(32);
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

            _avoidanceComponents = World.GetStash<MovementCollisionAvoidanceComponent>();
            _triangularPosComponents = World.GetStash<TriangularPosComponent>();
            _nextPositionComponents = World.GetStash<NextPositionComponent>();
            _positionComponents = World.GetStash<PositionComponent>();
            _cellBlocks = World.GetStash<CellPassabilityBlockComponent>();

            _cellMovementData = World.GetStash<CellMovementDataComponent>();
        }

//        public override void OnUpdate(float deltaTime)
//        {
//            if (IsPaused)
//                return;

//            _movementCells.Clear();
//            World.Commit(); // otherwise will overlap with job scheduled changes

//            _entitiesMap.Clear();
//            foreach (var cellKvp in _entitiesNavMap.CellsMap)
//            {
//                _entitiesMap.Add(cellKvp.Key, cellKvp.Value);
//            }

//            var job = new MovementVectorsUpdateJob()
//            {
//                BlockedCellsFilter = _blockedCellsFilter.AsNative(),
//                CellBlocks = _cellBlocks.AsNative(),
//                CellMovementDatas = _cellMovementData.AsNative(),

//                OccupationCellsFilter = _occupationCellsFilter.AsNative(),
//                Avoidances = _avoidanceComponents.AsNative(),
//                NextPositions = _nextPositionComponents.AsNative(),
//                TriangularPositions = _triangularPosComponents.AsNative(),
//                WorldPositions = _positionComponents.AsNative(),
//                EntitiesMap = _entitiesMap.AsReadOnly(),

//                MovementProjectionsFilter = _movementProjectionsFilter.AsNative()
//            };
//            World.JobHandle = job.Schedule(World.JobHandle);

//#if MORPEH_JOB_TRACKING
//            UnityEngine.Debug.Log("MovementVectorsUpdateJob");
//#endif
//        }

        protected override void InternalDispose()
        {
            base.InternalDispose();
            _entitiesMap.Dispose();
        }

        public override void OnUpdate(float deltaTime)
        {
            if (IsPaused)
                return;

            _movementCells.Clear();

            // blocked cells:
            foreach (var cellEntity in _blockedCellsFilter)
            {
                var blockComponent = _cellBlocks.Get(cellEntity);
                _movementCells.ApplyCellBlock(cellEntity, blockComponent.PrimaryOccupationEntity);
            }

            // current occupation cells
            foreach (var entity in _occupationCellsFilter)
            {
                var avoidanceComponent = _avoidanceComponents.Get(entity);
                var currentTripos = _triangularPosComponents.Get(entity).Value;
                var worldPos = _positionComponents.Get(entity).Value;

                var nextPosComponent = _nextPositionComponents.Get(entity, out var haveNextPos);
                float2 moveDir;
                if (haveNextPos)
                {
                    var nextPos = nextPosComponent.WorldPosXZ;
                    moveDir = nextPos - worldPos.xz;
                }
                else
                {
                    moveDir = float2.zero;
                }

                if (avoidanceComponent.RadiusInUnits == 0f)
                {
                    var currentCellData = new CellMovementData(
                   entity,
                   avoidanceComponent.Priority,
                   moveDir,
                   projectionIndex: 0,
                   occupationLevelFlags: avoidanceComponent.OccupationFlags);

                    _movementCells.TryWriteCell(currentTripos, currentCellData);
                }
                else
                {
                    AffectedTrianglesCalculator.CalculateRoundAffectedTrianglesManaged(_resultsOperator, worldPos, avoidanceComponent.RadiusInUnits, _map.TriangleHeight);

                    foreach (var tripos in _resultsOperator.List)
                    {
                        var cellData = new CellMovementData(
                           entity,
                           avoidanceComponent.Priority,
                           moveDir,
                           projectionIndex: TriangularMath.CalculateDistance(tripos, currentTripos),
                           occupationLevelFlags: avoidanceComponent.OccupationFlags);
                        _movementCells.TryWriteCell(tripos, cellData);
                    }
                    _resultsOperator.Clear();
                }

            }

            // move cells

            foreach (var entity in _movementProjectionsFilter)
            {
                var avoidanceComponent = _avoidanceComponents.Get(entity);
                var currentTripos = _triangularPosComponents.Get(entity).Value;
                var pos = _positionComponents.Get(entity).Value.xz;

                var nextPosComponent = _nextPositionComponents.Get(entity);
                var nextPos = nextPosComponent.WorldPosXZ;
                var moveDir = nextPos - pos;

                var nextTripos = nextPosComponent.Tripos;
                if (nextTripos != currentTripos)
                {
                    // NOTE: count only on 1 neighbour triangle cell, will not work for very fast objects
                    var nextCellData = new CellMovementData(
                        entity,
                        avoidanceComponent.Priority,
                        moveDir,
                        projectionIndex: 1,
                        occupationLevelFlags: avoidanceComponent.OccupationFlags);

                    _movementCells.TryWriteCell(nextTripos, nextCellData);
                }
            }
            //UnityEngine.Debug.Log($"-------");
        }
    }
}