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
    // optimized by Google AI
    public struct MovementDensityUpdateJob : IJob
    {
        [ReadOnly] public NativeFilter Filter;
        [ReadOnly] public NativeStash<CellEntityComponent> Cells;
        [ReadOnly] public NativeHashMap<IntTriangularPos, CellMovementData>.ReadOnly ActualMovementMap;
        public NativeHashMap<IntTriangularPos, float> MovementDensityMap;

        private const float OCCUPIED_CELL_DENSITY = 1f;
        private const float PROJECTED_CELL_DENSITY = 0.75f;
        private const float NEIGHBOUR_CELL_DENSITY = 0.5f;       

        public void Execute()
        {
            var peakOffsets = new PeakNeighbourOffsets();
            var valleyOffsets = new ValleyNeighbourOffsets();

            foreach (var kvp in ActualMovementMap)
            {
                if (kvp.Value.ProjectionStepIndex != 0)
                    continue;

                var tripos = kvp.Key;
                TryUpdateDensityValue(tripos, kvp.Value.IsRealOccupationCell ? OCCUPIED_CELL_DENSITY : PROJECTED_CELL_DENSITY);

                if (tripos.IsPeak)
                {
                    foreach (var neighbourPos in new TriangleNeighboursEnumerator<PeakNeighbourOffsets>(tripos, peakOffsets))
                    {
                        TryUpdateDensityValue(neighbourPos, NEIGHBOUR_CELL_DENSITY);
                    }
                }
                else
                {
                    foreach (var neighbourPos in new TriangleNeighboursEnumerator<ValleyNeighbourOffsets>(tripos, valleyOffsets))
                    {
                        TryUpdateDensityValue(neighbourPos, NEIGHBOUR_CELL_DENSITY);
                    }
                }
            }
        }

        private void TryUpdateDensityValue(IntTriangularPos tripos, float newDensity)
        {
            var cellDensityValue = MovementDensityMap.TryGetValue(tripos, out var existingCellValue) ? existingCellValue : 0f;
            cellDensityValue = math.max(cellDensityValue, newDensity);
            MovementDensityMap[tripos] = cellDensityValue;
        }
    }
}
