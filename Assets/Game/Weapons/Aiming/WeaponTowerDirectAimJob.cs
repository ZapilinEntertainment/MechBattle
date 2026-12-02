using Scellecs.Morpeh.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    [BurstCompile]
    public struct WeaponTowerDirectAimJob : IJob
    {
        [ReadOnly] public NativeFilter ToweredWeaponsFilter;
        [ReadOnly] public NativeStash<WeaponTowerComponent> Towers;
        [ReadOnly] public NativeStash<WeaponTargetPositionComponent> TargetPosition;
        [ReadOnly] public NativeStash<PositionComponent> Positions;
        [ReadOnly] public NativeStash<RotationComponent> Rotations;
        public NativeStash<LocalTargetRotationComponent> Aims;

        public void Execute()
        {
            for (var i = 0; i < ToweredWeaponsFilter.length; i++)
            {
                var weaponEntity = ToweredWeaponsFilter[i];
                var towerEntity = Towers.Get(weaponEntity).TowerEntity;
                var targetPos = TargetPosition.Get(weaponEntity).Value;

                var weaponPos = Positions.Get(weaponEntity).Value;
                var weaponRot = Rotations.Get(weaponEntity).Value;

                var targetLocalPos = MathExtensions.InverseTransformPoint(targetPos, weaponPos, weaponRot);
                var normalizedTargetDir = math.normalize(new float3(targetLocalPos.x, 0f, targetLocalPos.z));

                var targetRotation = math.normalize(quaternion.LookRotation(normalizedTargetDir, math.up()));
                Aims.Get(towerEntity).Value = targetRotation;
            }            
        }
    }
}
