using Unity.Jobs;
using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Scellecs.Morpeh;
using ZE.MechBattle.Ecs;
using Unity.Mathematics;

namespace ZE.MechBattle
{
    [BurstCompile]
    public struct ChildPointEntityParallelUpdateJob : IJobParallelFor
    {
        public int HandlingDepth;

        [ReadOnly] public NativeFilter LevelFilter;
        [ReadOnly] public NativeStash<ParentEntityComponent> ParentStash;
        [ReadOnly] public NativeStash<LocalPositionComponent> LocalPositions;
        [ReadOnly] public NativeStash<LocalRotationComponent> LocalRotations;
        [ReadOnly] public NativeStash<TransformDepthComponent> TransformDepth;

        // Атрибут обязателен для IJobParallelFor при записи в NativeStash по произвольному Entity
        [NativeDisableParallelForRestriction] public NativeStash<HexCoordComponent> HexCoords;
        [NativeDisableParallelForRestriction] public NativeStash<TriangularPosComponent> TriangularPositions;
        [NativeDisableParallelForRestriction] public NativeStash<PositionComponent> Positions;
        [NativeDisableParallelForRestriction] public NativeStash<RotationComponent> Rotations;

        public void Execute(int index)
        {
            var childEntity = LevelFilter[index];
            var depth = TransformDepth.Get(childEntity).Value;

            if (depth != HandlingDepth)
                return;

            var parentEntity = ParentStash.Get(childEntity, out var haveParent).Value;
            if (!haveParent)
                // no idea how it this happen, however it does sometimes
                return;

            // Синхронизация координат сетки
            TriangularPositions.Get(childEntity).Value = TriangularPositions.Get(parentEntity).Value;
            HexCoords.Get(childEntity).Value = HexCoords.Get(parentEntity).Value;

            // Чтение локальных смещений потомка
            var localPos = LocalPositions.Get(childEntity).Value;
            var localRot = LocalRotations.Get(childEntity).Value;

            // Чтение мировых координат родителя
            var parentWorldPos = Positions.Get(parentEntity).Value;
            var parentWorldRot = Rotations.Get(parentEntity).Value;

            // Расчёт мировой позиции и поворота потомка
            var globalPos = parentWorldPos + math.mul(parentWorldRot, localPos);
            var globalRot = math.normalize(math.mul(parentWorldRot, localRot));

    //        if (math.any(math.isnan(globalPos)) || math.any(math.isinf(globalPos)) ||
    //math.any(math.isnan(globalRot.value)) || math.any(math.isinf(globalRot.value)))
    //        {
    //            UnityEngine.Debug.LogError($"[NaN Detected] Child Entity: {childEntity.Id}, Parent Entity: {parentEntity.Id}, " +
    //                                       $"ParentPos: {parentWorldPos}, ParentRot: {parentWorldRot.value}, " +
    //                                       $"LocalPos: {localPos}, LocalRot: {localRot.value}");
    //            return; // Не записываем битые данные
    //        }

            // Запись результата
            Positions.Get(childEntity).Value = globalPos;
            Rotations.Get(childEntity).Value = globalRot;

           
        }
    }
}
