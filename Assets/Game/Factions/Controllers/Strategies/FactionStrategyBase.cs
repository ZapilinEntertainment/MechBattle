using Scellecs.Morpeh;
using UnityEngine;

namespace ZE.MechBattle.FactionControls
{
    public abstract class FactionStrategyBase<T> : IFactionControlStrategy where T : struct, IComponent
    {
        [SerializeField] private T _component;

        public void Apply(Entity entity, World world, PlayerKey playerKey)
        {
            var stash = world.GetStash<T>();
            stash.Add(entity, _component);
        }
    }
}
