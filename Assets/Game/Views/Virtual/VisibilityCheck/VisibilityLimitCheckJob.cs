using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    [BurstCompile]
    public struct VisibilityLimitCheckJob : IJobParallelFor
    {
        [ReadOnly] public NativeFilter Filter;
        [ReadOnly] public NativeStash<VirtualViewComponent> VirtualViews;
        [ReadOnly] public NativeStash<PositionComponent> Positions;
        public NativeStash<ViewVisibilityStateComponent> Visibilities;
        public float3 CameraPosition;
        private const VisibilityStateFlag VISIBILITY_LIMIT_REACHED_MASK = ~VisibilityStateFlag.InVisibilityLimit;

        public void Execute(int index)
        {
            var entity = Filter[index];
            var virtualViewComponent = VirtualViews.Get(entity);
            var limit = virtualViewComponent.VisibilityLimit;
            ref var visibilityComponent = ref Visibilities.Get(entity);

            if (limit == 0f)
            {
                visibilityComponent.Value |= VisibilityStateFlag.InVisibilityLimit;
                return;
            }


            var size = VisualSizeCalculator.Calculate(virtualViewComponent.Scale);

            var position = Positions.Get(entity).Value;
            var distance = math.distance(position, CameraPosition);
            var viewCf = size / distance;
            if (viewCf > virtualViewComponent.VisibilityLimit)
                visibilityComponent.Value |= VisibilityStateFlag.InVisibilityLimit;
            else
                visibilityComponent.Value &= VISIBILITY_LIMIT_REACHED_MASK;
        }
    }
}
