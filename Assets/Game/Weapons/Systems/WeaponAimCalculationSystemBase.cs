using Scellecs.Morpeh;
using Unity.Mathematics;
using Unity.IL2CPP.CompilerServices;
using VContainer;
using Scellecs.Morpeh.Native;
using Unity.Jobs;

namespace ZE.MechBattle.Ecs
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public abstract class WeaponAimCalculationSystemBase<T> : PausableSystem
        where T : unmanaged, IWeaponAimTagComponent
    {
        protected Stash<WeaponBarrelComponent> _weaponBarrels;
        protected Stash<LocalTargetRotationComponent> _aims;
        protected Stash<WeaponTargetPositionComponent> _targetPositions;
        protected Stash<WeaponTowerComponent> _weaponTowers;
        protected Stash<PositionComponent> _positions;
        protected Stash<RotationComponent> _rotations;
        protected readonly TransformAspectHandler _transformAspectHandler;

        protected Filter _aimingTowerWeaponsFilter;
        protected Filter _aimingBarrelWeaponsFilter;        

        [Inject]
        public WeaponAimCalculationSystemBase(TransformAspectHandler transformAspectHandler, SceneFlagsManager sceneFlagsManager) : base(sceneFlagsManager)
        {
            _transformAspectHandler = transformAspectHandler;
        }

        public override void OnAwake()
        {
            _aimingTowerWeaponsFilter = World.Filter
                .With<WeaponTowerComponent>()
                .With<WeaponTargetPositionComponent>()
                .With<T>()
                .Build();

            _aimingBarrelWeaponsFilter = GetBarrelFilterBuilder()
                .Build();

            _targetPositions = World.GetStash<WeaponTargetPositionComponent>();
            _aims = World.GetStash<LocalTargetRotationComponent>();

            _weaponTowers = World.GetStash<WeaponTowerComponent>();
            _weaponBarrels = World.GetStash<WeaponBarrelComponent>();

            _positions = World.GetStash<PositionComponent>();
            _rotations = World.GetStash<RotationComponent>();
        }

        public override void OnUpdate(float deltaTime)
        {
            if (IsPaused) return;

            AimTowers();
            AimBarrels();            
        }

        protected virtual void AimTowers()
        {
            foreach (var weaponEntity in _aimingTowerWeaponsFilter)
            {
                var towerEntity = _weaponTowers.Get(weaponEntity).TowerEntity;
                var targetPos = _targetPositions.Get(weaponEntity).Value;

                var weaponPoint = _transformAspectHandler.GetPoint(weaponEntity);

                var targetLocalPos = MathExtensions.InverseTransformPoint(targetPos, weaponPoint.pos, weaponPoint.rot);
                var normalizedTargetDir = math.normalize(new float3(targetLocalPos.x, 0f, targetLocalPos.z));

                var targetRotation = math.normalize(quaternion.LookRotation(normalizedTargetDir, math.up()));
                _aims.Set(towerEntity, new() { Value = targetRotation });
            }
        }

        protected virtual void AimBarrels()
        {
            foreach (var weaponEntity in _aimingBarrelWeaponsFilter)
            {
                SetBarrelAim(weaponEntity);
            }
        }

        protected abstract void SetBarrelAim(Entity weaponEntity);

        protected void SetBarrelLocalAim(Entity barrelEntity, float3 normalizedTargetDir)
        {
            var localRotation = math.normalize(quaternion.LookRotation(normalizedTargetDir, math.up()));
            _aims.Set(barrelEntity, new() { Value = localRotation });
        }

        protected virtual FilterBuilder GetBarrelFilterBuilder() => World.Filter
                .With<WeaponBarrelComponent>()
                .With<WeaponTargetPositionComponent>()
                .With<T>();
    }
}