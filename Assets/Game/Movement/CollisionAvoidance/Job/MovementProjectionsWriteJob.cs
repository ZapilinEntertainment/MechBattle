using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using ZE.MechBattle.Ecs;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle
{
    [BurstCompile]
    public struct MovementProjectionsWriteJob : IJob
    {
        [ReadOnly] public NativeFilter MovementProjectionsFilter;
        [ReadOnly] public NativeStash<MovementCollisionAvoidanceComponent> Avoidances;
        [ReadOnly] public NativeStash<TriangularPosComponent> TriangularPositions;
        [ReadOnly] public NativeStash<PositionComponent> WorldPositions;
        [ReadOnly] public NativeStash<NextPositionComponent> NextPositions;
        [ReadOnly] public NativeParallelHashMap<IntTriangularPos, Entity>.ReadOnly CellsMap;
        public NativeHashMap<Entity, CellMovementData> ActualMovementMap;

        public void Execute()
        {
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

                    CellMovementDataMapLogic.TryWriteCell(
                        nextTripos,
                        nextCellData,
                        CellsMap,
                        ActualMovementMap);
                }
            }
          
        }
    }
}
