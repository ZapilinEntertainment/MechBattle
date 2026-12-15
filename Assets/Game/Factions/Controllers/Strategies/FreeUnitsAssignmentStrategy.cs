using Scellecs.Morpeh;
using System;
using UnityEngine;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.FactionControls
{
    [Serializable]
    public class FreeUnitsAssignmentStrategy : IFactionControlStrategy
    {
        [SerializeField] private FreeUnitsActionsFlag _flags;
        [SerializeField] private int _searchRadiusTriangle;
        [SerializeField] private int _minUnitsCount;
        [SerializeField] private int _maxUnitsCount;

        public void Apply(Entity entity, World world, PlayerKey playerKey)
        {
            var stash = world.GetStash<FreeUnitsStrategyComponent>();
            stash.Set(entity, new()
            {
                Flags = (int)_flags,
                TriangleRadius = _searchRadiusTriangle,
                MinUnitsInSquad = _minUnitsCount,
                MaxUnitsInSquad = _maxUnitsCount
            });
        }
    }
}
