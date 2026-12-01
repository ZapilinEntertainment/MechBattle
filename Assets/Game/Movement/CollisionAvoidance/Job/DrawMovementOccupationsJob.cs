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
    public struct DrawMovementOccupationsJob : IJob
    {
        [ReadOnly] public NativeFilter OccupationCellsFilter;
        [ReadOnly] public NativeStash<MovementCollisionAvoidanceComponent> Avoidances;
        [ReadOnly] public NativeStash<TriangularPosComponent> TriangularPositions;
        [ReadOnly] public NativeStash<PositionComponent> WorldPositions;
        [ReadOnly] public NativeStash<NextPositionComponent> NextPositions;
        public NativeHashMap<IntTriangularPos, CellMovementData> MovementMap;
        public float TriangleHeight;

        private readonly struct MultiCellOperator : AffectedTrianglesCalculator.IAffectedCellsOperator
        {
            private readonly Entity _entity;
            private readonly MovementCollisionAvoidanceComponent _avoidance;
            private readonly float2 _moveDir;
            private readonly IntTriangularPos _tripos;
            private readonly NativeHashMap<IntTriangularPos, CellMovementData> _movementMap;

            public MultiCellOperator(Entity entity, MovementCollisionAvoidanceComponent avoidance, float2 moveDir, IntTriangularPos tripos, NativeHashMap<IntTriangularPos, CellMovementData> movementMap)
            {
                _entity = entity;
                _avoidance = avoidance;
                _moveDir = moveDir;
                _tripos = tripos;
                _movementMap = movementMap;
            }

            public void AddCell(IntTriangularPos tripos)
            {
                var cellData = new CellMovementData(
                           _entity,
                           _avoidance.Priority,
                           _moveDir,
                           projectionIndex: TriangularMath.CalculateDistance(tripos, _tripos),
                           occupationLevelFlags: _avoidance.OccupationFlags);
                CellMovementDataMapLogic.TryWriteCell(tripos, cellData, _movementMap);
            }
        }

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

                    CellMovementDataMapLogic.TryWriteCell(currentTripos, currentCellData, MovementMap);
                }
                else
                {
                    var multicellEntityOperator = new MultiCellOperator(entity, avoidanceComponent, moveDir, currentTripos, MovementMap);
                    AffectedTrianglesCalculator.CalculateRoundAffectedTrianglesUnmanaged(multicellEntityOperator, worldPos, avoidanceComponent.RadiusInUnits, TriangleHeight);
                }
            }           
        }
    }
}
