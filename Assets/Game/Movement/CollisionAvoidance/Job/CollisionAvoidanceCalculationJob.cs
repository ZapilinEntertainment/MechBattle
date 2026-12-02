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
    public struct CollisionAvoidanceCalculationJob : IJob
    {
        [ReadOnly] public NativeFilter NativeFilter;
        public NativeHashMap<IntTriangularPos, CellMovementData> MovementMap;

        [ReadOnly] public NativeStash<NextPositionComponent> NextPositions;
        [ReadOnly] public NativeStash<WaypointMoveTargetComponent> Waypoints;
        [ReadOnly] public NativeStash<TriangularPosComponent> TriangularPositions;
        [ReadOnly] public NativeStash<PositionComponent> Positions;
        [ReadOnly] public NativeStash<MovementCollisionAvoidanceComponent> Avoidances;

        public float InvertedTriangleHeight;

        public struct ResultStruct
        {
            public bool IsValid;
            public Entity Entity;
            public NextPositionComponent NextPositionComponent;
            public bool RemoveWaypoint;
        }

        [WriteOnly] public NativeArray<ResultStruct> Results;

        public void Execute()
        {
            for (var i = 0; i < NativeFilter.length;i++)
            {
                var entity = NativeFilter[i];

                var nextPosComponent = NextPositions.Get(entity);

                // NOTE: target tripos may be in jump-triangle (vertex neighbourhood only), 
                // so we use waypoint target, not nextPosition.Tripos
                // it may cause some problems someday, need more complicated check logic here
                var nextTripos = Waypoints.Get(entity).TriangularPos;
                var currentTripos = TriangularPositions.Get(entity).Value;

                var currentWorldPos = Positions.Get(entity).Value.xz;
                var moveDir = nextPosComponent.WorldPosXZ - currentWorldPos;

                if (!MovementMap.TryGetValue(nextTripos, out var moveCell))
                {
                    var avoidance = Avoidances.Get(entity);
                    var cellData = new CellMovementData(entity, avoidance.Priority, moveDir, 1, avoidance.OccupationFlags);
                    MovementMap.TryAdd(nextTripos, cellData);
                    Results[i] = default;
                    continue;
                }
                else
                {
                    if (moveCell.Entity == entity)
                    {
                        Results[i] = default;
                        continue;
                    }
                    else
                    {
                        if (nextTripos == currentTripos)
                        {
                            Results[i] = GoThrough(entity, currentWorldPos, nextPosComponent.WorldPosXZ, 0.1f);
                            continue;
                        }
                        else
                        {

                            Results[i] = StandStill(entity);
                            continue;
                        }
                    }

                }
            }
        }

        private ResultStruct GoThrough(Entity entity, float2 currentWorldPos, float2 prevNextWorldPos, float speedCf)
        {
            var moveDir = speedCf * (prevNextWorldPos - currentWorldPos);
            var nextPos = currentWorldPos + moveDir;
            var nextTripos = TriangularMath.WorldToTrianglePosInvertedHeight(new float3(nextPos.x, 0f, nextPos.y), InvertedTriangleHeight);

            return new()
            {
                IsValid = true,
                Entity = entity,
                NextPositionComponent = new NextPositionComponent(nextPos, nextTripos, math.length(moveDir)),
            };
        }

        private ResultStruct StandStill(Entity entity) => new()
        {
            IsValid = true,
            RemoveWaypoint = true,
            Entity = entity,
            NextPositionComponent = new(Positions.Get(entity).Value.xz, TriangularPositions.Get(entity).Value, 0f)
        };
    }
}
