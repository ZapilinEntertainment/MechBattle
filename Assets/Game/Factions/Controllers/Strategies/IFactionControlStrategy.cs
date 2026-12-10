using Scellecs.Morpeh;

namespace ZE.MechBattle
{
    public interface IFactionControlStrategy
    {
        void Apply(Entity factionControllerEntity, World world, PlayerKey playerKey);    
    }
}
