using Scellecs.Morpeh;
using System;
using UnityEngine;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.FactionControls
{
    [Serializable]
    public class HexCaptureStrategy : IFactionControlStrategy
    {
        [SerializeField] private HexCaptureStrategyComponent[] _targets;

        public void Apply(Entity factionControllerEntity, World world, PlayerKey playerKey)
        {
            var strategiesStash = world.GetStash<HexCaptureStrategyComponent>();
            var affiliationStash = world.GetStash<PlayerAffiliationComponent>();
            var parentsStash = world.GetStash<ParentEntityComponent>();

            foreach (var target in _targets)
            {
                var strategyEntity = world.CreateEntity();
                parentsStash.Add(strategyEntity, new(factionControllerEntity));
                affiliationStash.Add(strategyEntity, new(playerKey));
                strategiesStash.Add(strategyEntity, target);
            }
        }
    }
}
