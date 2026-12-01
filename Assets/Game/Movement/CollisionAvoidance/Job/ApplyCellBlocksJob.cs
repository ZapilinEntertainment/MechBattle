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
    public struct ApplyCellBlocksJob : IJob
    {
        [ReadOnly] public NativeFilter BlockedCellsFilter;
        [ReadOnly] public NativeStash<CellPassabilityBlockComponent> CellBlocks;
        [ReadOnly] public NativeStash<CellEntityComponent> CellComponents;
        public NativeHashMap<IntTriangularPos, CellMovementData> ActualMovementMap;

        public void Execute()
        {
            for (var i = 0; i < BlockedCellsFilter.length; i++)
            {
                var cellEntity = BlockedCellsFilter[i];

                #region apply cell block
                var blockComponent = CellBlocks.Get(cellEntity, out var exists);

#if UNITY_EDITOR
                if (!exists)
                {
                    UnityEngine.Debug.LogError("filtered blocked cell have no block component");
                    continue;
                }
                    
#endif

                var occupationFlags = blockComponent.OccupationFlags;
                var tripos = CellComponents.Get(cellEntity).Tripos;
                if (ActualMovementMap.TryGetValue(tripos, out var cellMovementData))
                    blockComponent.OccupationFlags = blockComponent.OccupationFlags | cellMovementData.OccupationFlags;

                CellMovementDataMapLogic.TryBlockCell(tripos, blockComponent, ActualMovementMap);
                #endregion
            }
        }

    }
}
