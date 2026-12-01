using Scellecs.Morpeh;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle
{
    [BurstCompile]
    public struct PrepareApplicationCellsJob<T> : IJob
        where T : unmanaged
    {
        public readonly struct Result
        {
            public readonly bool IsValid;
            public readonly T Value;
            public readonly Entity CellEntity;

            public Result(T value, Entity cellEntity)
            {
                IsValid = true;
                Value = value;
                CellEntity = cellEntity;
            }
        }

        [WriteOnly] public NativeList<Result> Results;
        [ReadOnly] public NativeParallelHashMap<IntTriangularPos, Entity> CellsMap;
        [ReadOnly] public NativeHashMap<IntTriangularPos, T> Data;

        public void Execute()
        {
            foreach (var kvp in Data)
            {
                if (CellsMap.TryGetValue(kvp.Key, out var cellEntity))
                {
                    Results.AddNoResize(new(kvp.Value, cellEntity)); 
                }
            }
        }
    }
}
