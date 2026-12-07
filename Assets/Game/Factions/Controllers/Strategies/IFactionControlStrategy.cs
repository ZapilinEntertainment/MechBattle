using Scellecs.Morpeh;

namespace ZE.MechBattle
{
    public interface IFactionControlStrategy
    {
        void Apply(Entity entity, World world);    
    }
}
