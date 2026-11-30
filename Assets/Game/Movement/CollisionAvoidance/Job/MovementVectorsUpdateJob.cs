using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using ZE.MechBattle.Ecs;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle
{
    [BurstCompile]
    public struct MovementVectorsUpdateJob : IJob
    {
        [ReadOnly] public NativeFilter BlockedCellsFilter;
        [ReadOnly] public NativeStash<CellPassabilityBlockComponent> CellBlocks;
        public NativeStash<CellMovementDataComponent> CellMovementDatas;

        [ReadOnly] public NativeFilter OccupationCellsFilter;
        [ReadOnly] public NativeStash<MovementCollisionAvoidanceComponent> Avoidances;
        [ReadOnly] public NativeStash<TriangularPosComponent> TriangularPositions;
        [ReadOnly] public NativeStash<PositionComponent> WorldPositions;
        [ReadOnly] public NativeStash<NextPositionComponent> NextPositions;
        [ReadOnly] public NativeHashMap<IntTriangularPos, Entity>.ReadOnly EntitiesMap;

        [ReadOnly] public NativeFilter MovementProjectionsFilter;

        public void Execute()
        {
            // blocked cells:
            for (var i = 0; i < BlockedCellsFilter.length; i++)
            {
                var cellEntity = BlockedCellsFilter[i];
                var blockComponent = CellBlocks.Get(cellEntity);
                ApplyCellBlock(cellEntity, blockComponent.PrimaryOccupationEntity);
            }


            // current occupation cells
            for (var i = 0; i < OccupationCellsFilter.length; i++)
            {
                var entity = OccupationCellsFilter[i];
                var avoidanceComponent = Avoidances.Get(entity);
                var currentTripos = TriangularPositions.Get(entity).Value;
                var worldPos = WorldPositions.Get(entity).Value;

                var nextPosComponent = NextPositions.Get(entity, out var haveNextPos);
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

                    TryWriteCell(currentTripos, currentCellData);
                }
                else
                {
                    //AffectedTrianglesCalculator.CalculateRoundAffectedTrianglesUnmanaged(_resultsOperator, worldPos, avoidanceComponent.RadiusInUnits, _map.TriangleHeight);

                    //foreach (var tripos in _resultsOperator.List)
                    //{
                    //    var cellData = new CellMovementData(
                    //       entity,
                    //       avoidanceComponent.Priority,
                    //       moveDir,
                    //       projectionIndex: TriangularMath.CalculateDistance(tripos, currentTripos),
                    //       occupationLevelFlags: avoidanceComponent.OccupationFlags);
                    //    _movementCells.TryWriteCell(tripos, cellData);
                    //}
                    //_resultsOperator.Clear();
                }

            }

            // move cells

            for (var i = 0; i < MovementProjectionsFilter.length; i++)
            {
                var entity = MovementProjectionsFilter[i];
                var avoidanceComponent = Avoidances.Get(entity);
                var currentTripos = TriangularPositions.Get(entity).Value;
                var pos = WorldPositions.Get(entity).Value.xz;

                var nextPosComponent = NextPositions.Get(entity);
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

                    TryWriteCell(nextTripos, nextCellData);
                }
            }
        }

        private void ApplyCellBlock(Entity cellEntity, Entity blockerEntity)
        {
            var blockComponent = CellBlocks.Get(cellEntity, out var exists);
            if (!exists)
                return;

            var occupationFlags = blockComponent.OccupationFlags;
            if (TryGetCellData(cellEntity, out var existingData))
                occupationFlags |= existingData.OccupationFlags;

            SetCellData(cellEntity, new(blockerEntity, MovementCollisionAvoidancePriority.Immovable, float2.zero, 0, occupationFlags));
        }

        private bool TryGetCellData(Entity entity, out CellMovementData cellData)
        {
            var component = CellMovementDatas.Get(entity, out var exists);
            if (exists)
            {
                cellData = component.Value;
                return true;
            }
            else
            {
                cellData = default;
                return false;
            }
        }

        private void SetCellData(Entity entity, CellMovementData cellData) =>
            CellMovementDatas.Get(entity).Value = cellData;

        public bool TryWriteCell(IntTriangularPos tripos, CellMovementData cellData)
        {
            if (!EntitiesMap.TryGetValue(tripos, out var cellEntity))
                return false;

            if (TryGetCellData(cellEntity, out var existingCellData) && existingCellData > cellData)
                return false;

            SetCellData(cellEntity, cellData);
            return true;
        }
    }
}
