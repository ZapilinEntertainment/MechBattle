using Scellecs.Morpeh;
using Unity.Mathematics;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh.Native;
using Unity.Jobs;
using Unity.Collections;
using ZE.Utils;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class WeaponDirectAimCalculationSystem : WeaponAimCalculationSystemBase<WeaponDirectAimTag> 
    {

        public WeaponDirectAimCalculationSystem(TransformAspectHandler transformAspectHandler, SceneFlagsManager sceneFlagsManager) : base(transformAspectHandler, sceneFlagsManager)
        {
        }

        protected override void AimTowers()
        {
            var nativeFilter = _aimingBarrelWeaponsFilter.AsNative();
            var job = new WeaponTowerDirectAimJob()
            {
                ToweredWeaponsFilter = nativeFilter,
                Aims = _aims.AsNative(),
                Positions = _positions.AsNative(),
                Rotations = _rotations.AsNative(),
                TargetPosition = _targetPositions.AsNative(),
                Towers = _weaponTowers.AsNative()
            };
            job.Run();
        }

        protected override void AimBarrels()
        {
            var job = new WeaponBarrelDirectAimJob()
            {
                AimingBarrelWeaponFilter = _aimingBarrelWeaponsFilter.AsNative(),
                Aims = _aims.AsNative(),
                Barrels = _weaponBarrels.AsNative(),
                Positions = _positions.AsNative(),
                Rotations = _rotations.AsNative(),
                TargetPositions = _targetPositions.AsNative(),
                Towers = _weaponTowers.AsNative()
            };
            job.Run();
        }

        protected override void SetBarrelAim(Entity weaponEntity)
        {
            //var targetPos = _targetPositions.Get(weaponEntity).Value;
            //var towerComponent = _weaponTowers.Get(weaponEntity, out var haveTower);
            //var parentPoint = _transformAspectHandler.GetPoint(haveTower ? towerComponent.TowerEntity : weaponEntity);
            //var localTargetPos = MathExtensions.InverseTransformPoint(targetPos, parentPoint.pos, parentPoint.rot);

            //var barrelEntity = _weaponBarrels.Get(weaponEntity).BarrelEntity;

            //float3 normalizedTargetDir;
            //if (haveTower)
            //{
            //    // only up\down
            //    var groundVectorLength = math.length(localTargetPos.xz);
            //    normalizedTargetDir = math.normalize(new float3(0f, localTargetPos.y, groundVectorLength));
            //}
            //else
            //{
            //    //full aim
            //    normalizedTargetDir = math.normalize(localTargetPos);
            //}

            //SetBarrelLocalAim(barrelEntity, normalizedTargetDir);
        }
    }
}