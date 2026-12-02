using Scellecs.Morpeh;
using System;
using UnityEngine;
using VContainer;
using ZE.MechBattle.Colliders;
using ZE.MechBattle.Units;

namespace ZE.MechBattle
{
    [Serializable]
    public class UnitSingleColliderConfig : IUnitFeatureConfig
    {
        [field:SerializeField] public ColliderSetupInfo SetupInfo { get; private set; }
    }

    [Serializable]
    public class UnitColliderApplier : UnitFeatureApplierBase<UnitSingleColliderConfig>
    {
        private readonly CollidersFactory _collidersFactory;

        [Inject]
        public UnitColliderApplier(CollidersFactory collidersFactory)
        {
            _collidersFactory = collidersFactory;
        }

        public override void ApplyUnitFeature(Entity entity, UnitSingleColliderConfig config)
        {
            _collidersFactory.BuildCollider(entity, entity, config.SetupInfo);
        }

        public override bool TryCacheApplier(IUnitConfig config, out ICachedApplier position)
        {
            if (config.TryGetFeaturedConfig<UnitSingleColliderConfig>(out var colliderConfig))
            {
                position = new SpecificatedConfigCachedApplier<UnitColliderApplier, UnitSingleColliderConfig>(this, colliderConfig);
                return true;
            }
            else
            {
                position = default;
                return false;
            }
        }
    }
}
