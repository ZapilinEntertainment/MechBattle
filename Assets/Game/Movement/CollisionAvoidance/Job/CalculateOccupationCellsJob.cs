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
    public struct CalculateOccupationCellsJob : IJob
    {
        [ReadOnly] public NativeFilter OccupationCellsFilter;
        [ReadOnly] public NativeStash<MovementCollisionAvoidanceComponent> Avoidances;
        [ReadOnly] public NativeStash<TriangularPosComponent> TriangularPositions;
        [ReadOnly] public NativeStash<PositionComponent> WorldPositions;
        [ReadOnly] public NativeStash<NextPositionComponent> NextPositions;
        [ReadOnly] public NativeParallelHashMap<IntTriangularPos, Entity>.ReadOnly CellsMap;
        public NativeHashMap<Entity, CellMovementData> ActualMovementMap;

        public void Execute()
        {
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

                    CellMovementDataMapLogic.TryWriteCell(currentTripos, currentCellData, CellsMap, ActualMovementMap);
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
        }
    }
}
