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
        [ReadOnly] public NativeHashMap<Entity, CellMovementData>.ReadOnly ActualMovementMap;
        [ReadOnly] public NativeParallelHashMap<IntTriangularPos, Entity>.ReadOnly CellsMap;

        public NativeStash<CellMovementDensityComponent> MovementDensity;

        private const float OCCUPIED_CELL_DENSITY = 1f;
        private const float NEIGHBOUR_CELL_DENSITY = 0.5f;

        public void Execute()
        {
            // 1. Быстрый сброс плотности всех клеток
            // (Если клеток > 2000, лучше вынести этот цикл в отдельный IJobParallelFor)
            var count = Filter.length;
            for (var i = 0; i < count; i++)
            {
                MovementDensity.Get(Filter[i]).Value = 0f;
            }

            // 2. Итерируемся ТОЛЬКО по активным записям в ActualMovementMap, а не по всей карте!
            var peakOffsets = new PeakNeighbourOffsets();
            var valleyOffsets = new ValleyNeighbourOffsets();

            foreach (var kvp in ActualMovementMap)
            {
                if (kvp.Value.ProjectionStepIndex != 0)
                    continue;

                var cellEntity = kvp.Key;
                MovementDensity.Get(cellEntity).Value = OCCUPIED_CELL_DENSITY;

                var tripos = Cells.Get(cellEntity).Tripos;

                if (tripos.IsPeak)
                {
                    foreach (var neighbourPos in new TriangleNeighboursEnumerator<PeakNeighbourOffsets>(tripos, peakOffsets))
                    {
                        if (CellsMap.TryGetValue(neighbourPos, out var neighbourCellEntity))
                        {
                            ref var density = ref MovementDensity.Get(neighbourCellEntity);
                            density.Value = math.max(density.Value, NEIGHBOUR_CELL_DENSITY);
                        }
                    }
                }
                else
                {
                    foreach (var neighbourPos in new TriangleNeighboursEnumerator<ValleyNeighbourOffsets>(tripos, valleyOffsets))
                    {
                        if (CellsMap.TryGetValue(neighbourPos, out var neighbourCellEntity))
                        {
                            ref var density = ref MovementDensity.Get(neighbourCellEntity);
                            density.Value = math.max(density.Value, NEIGHBOUR_CELL_DENSITY);
                        }
                    }
                }
            }
        }
    }
}
