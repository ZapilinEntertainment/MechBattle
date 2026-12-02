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
            IntTriangularPos tripos,
            CellPassabilityBlockComponent blockComponent,
            NativeHashMap<IntTriangularPos, CellMovementData> movementMap) =>
             movementMap.TryAdd(
                   tripos, 
                   new(blockComponent.PrimaryOccupationEntity, MovementCollisionAvoidancePriority.Immovable, float2.zero, 0, blockComponent.OccupationFlags));


        [BurstCompile]
        public static bool TryWriteCell(
            IntTriangularPos tripos, 
            CellMovementData cellData,
            NativeHashMap<IntTriangularPos, CellMovementData> movementMap)
        {
            if (movementMap.TryGetValue(tripos, out var existingCellData) && existingCellData > cellData)
                return false;

            return movementMap.TryAdd(tripos, cellData);
        }            

    }
}
