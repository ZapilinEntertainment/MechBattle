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
        private NativeArray<(Entity, quaternion)> _aimResults;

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
            var nativeFilter = _aimingBarrelWeaponsFilter.AsNative();
            _aimResults = ExtendNativeCollectionCommand.ExecuteIfNeeded(_aimResults, nativeFilter.length, Allocator.Persistent);

            // NOTE: write in array, because component may not exist

            var job = new WeaponBarrelDirectAimJob()
            {
                AimingBarrelWeaponFilter = nativeFilter,
                Aims = _aimResults,
                Barrels = _weaponBarrels.AsNative(),
                Positions = _positions.AsNative(),
                Rotations = _rotations.AsNative(),
                TargetPositions = _targetPositions.AsNative(),
                Towers = _weaponTowers.AsNative()
            };
            job.Run();

            for (var i = 0; i< nativeFilter.length; i++)
            {
                var result = _aimResults[i];
                _aims.Set(result.Item1, new() { Value = result.Item2 });
            }
        }

        protected override void SetBarrelAim(Entity weaponEntity)
        {
            var targetPos = _targetPositions.Get(weaponEntity).Value;
            var towerComponent = _weaponTowers.Get(weaponEntity, out var haveTower);
            var parentPoint = _transformAspectHandler.GetPoint(haveTower ? towerComponent.TowerEntity : weaponEntity);
            var localTargetPos = MathExtensions.InverseTransformPoint(targetPos, parentPoint.pos, parentPoint.rot);

            var barrelEntity = _weaponBarrels.Get(weaponEntity).BarrelEntity;

            float3 normalizedTargetDir;
            if (haveTower)
            {
                // only up\down
                var groundVectorLength = math.length(localTargetPos.xz);
                normalizedTargetDir = math.normalize(new float3(0f, localTargetPos.y, groundVectorLength));
            }
            else
            {
                //full aim
                normalizedTargetDir = math.normalize(localTargetPos);
            }

            SetBarrelLocalAim(barrelEntity, normalizedTargetDir);
        }

        protected override void InternalDispose()
        {
            _aimResults.Dispose();
            base.InternalDispose();
        }
    }
}