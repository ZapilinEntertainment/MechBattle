using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    [BurstCompile]
    public struct ApplyCellBlocksJob : IJob
    {
        [ReadOnly] public NativeFilter BlockedCellsFilter;
        [ReadOnly] public NativeStash<CellPassabilityBlockComponent> CellBlocks;
        public NativeHashMap<Entity, CellMovementData> ActualMovementMap;

        public void Execute()
        {
            for (var i = 0; i < BlockedCellsFilter.length; i++)
            {
                var cellEntity = BlockedCellsFilter[i];

                #region apply cell block
                var blockComponent = CellBlocks.Get(cellEntity, out var exists);
                if (!exists)
                    continue;

                var occupationFlags = blockComponent.OccupationFlags;
                if (ActualMovementMap.TryGetValue(cellEntity, out var cellMovementData))
                    blockComponent.OccupationFlags = blockComponent.OccupationFlags | cellMovementData.OccupationFlags;

                CellMovementDataMapLogic.TryBlockCell(cellEntity, blockComponent, ActualMovementMap);
                #endregion
            }
        }

    }
}
