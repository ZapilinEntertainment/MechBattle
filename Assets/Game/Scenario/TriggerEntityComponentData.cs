using Scellecs.Morpeh;

namespace ZE.MechBattle.Scenario
{
    internal interface ITriggerEntityComponentData
    {
        void Apply(Entity triggerEntity, World world);
    }

    internal abstract class TriggerEntityComponentData<T> where T : struct, IComponent
    {
        public T ComponentData { get; }


        public void Apply(Entity triggerEntity, World world)
        {
            var stash = world.GetStash<T>();
            stash.Set(triggerEntity, ComponentData);
        }
    }
}
