using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    [BurstCompile]
    public struct ColliderActivityRecalculationJob : IJobParallelFor
    {
        public float3 CameraPosition;
        [ReadOnly] public NativeFilter Filter;
        [ReadOnly] public NativeStash<PositionComponent> Positions;
        [ReadOnly] public NativeStash<ColliderActivityRangeComponent> ActivityRange;
        public NativeStash<ColliderActivityStatusComponent> ActivityStatus;

        public void Execute(int index)
        {
            var entity = Filter[index];
            var position = Positions.Get(entity).Value;
            var range = ActivityRange.Get(entity).Value;
            var distanceSq = math.distancesq(CameraPosition, position);
            ActivityStatus.Get(entity).NextActivity = distanceSq < range * range;
        }
    }
}
