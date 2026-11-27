using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    [BurstCompile]
    public struct WeaponBarrelDirectAimJob : IJob
    {
        [ReadOnly] public NativeFilter AimingBarrelWeaponFilter;
        [ReadOnly] public NativeStash<WeaponTargetPositionComponent> TargetPositions;
        [ReadOnly] public NativeStash<WeaponTowerComponent> Towers;
        [ReadOnly] public NativeStash<WeaponBarrelComponent> Barrels;
        [ReadOnly] public NativeStash<PositionComponent> Positions;
        [ReadOnly] public NativeStash<RotationComponent> Rotations;
        public NativeStash<LocalTargetRotationComponent> Aims;

        public void Execute()
        {
            for (var i = 0; i < AimingBarrelWeaponFilter.length; i++)
            {
                var weaponEntity = AimingBarrelWeaponFilter[i];
                var targetPos = TargetPositions.Get(weaponEntity).Value;
                var towerComponent = Towers.Get(weaponEntity, out var haveTower);

                var parentEntity = haveTower ? towerComponent.TowerEntity : weaponEntity;
                var parentPos = Positions.Get(parentEntity, out var parentPosExists).Value;
                var parentRot = Rotations.Get(parentEntity, out var parentRotExists).Value;
                if (!parentPosExists | !parentRotExists)
                    continue;

                var localTargetPos = MathExtensions.InverseTransformPoint(targetPos, parentPos, parentRot);

                var barrelEntity = Barrels.Get(weaponEntity).BarrelEntity;
                float3 normalizedTargetDir;
                if (haveTower)
                {
                    // only up\down
                    var groundVectorLength = math.length(localTargetPos.xz);
                    normalizedTargetDir = math.normalizesafe(new float3(0f, localTargetPos.y, groundVectorLength));
                }
                else
                {
                    //full aim
                    normalizedTargetDir = math.normalizesafe(localTargetPos);
                }

                var localRotation = math.normalize(quaternion.LookRotation(normalizedTargetDir, math.up()));
                Aims.Get(weaponEntity).Value = new quaternion(parentPos.x, parentRot.value.x, targetPos.x, 1f);
            }
        }
    }
}
