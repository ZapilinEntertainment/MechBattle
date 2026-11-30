using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using ZE.MechBattle.Ecs;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle
{
    public static class CellMovementDataMapLogic
    {

        [BurstCompile]
        public static bool TryBlockCell(
            Entity cellEntity,  
            CellPassabilityBlockComponent blockComponent,
            NativeHashMap<Entity, CellMovementData> MoveDataMap) =>
             MoveDataMap.TryAdd(
                   cellEntity, 
                   new(blockComponent.PrimaryOccupationEntity, MovementCollisionAvoidancePriority.Immovable, float2.zero, 0, blockComponent.OccupationFlags));

        [BurstCompile]
        public static bool TryWriteCell(
            IntTriangularPos tripos, 
            CellMovementData cellData,
            NativeParallelHashMap<IntTriangularPos, Entity>.ReadOnly cellsMap,
            NativeHashMap<Entity, CellMovementData> movementMap)
        {
            if (!cellsMap.TryGetValue(tripos, out var cellEntity))
                return false;

            if (movementMap.TryGetValue(cellEntity, out var existingCellData) && existingCellData > cellData)
                return false;

            return movementMap.TryAdd(cellEntity, cellData);
        }            

    }
}
