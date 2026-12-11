using Scellecs.Morpeh;
using VContainer;

namespace ZE.MechBattle.Scenario
{
    public abstract class TriggerApplierBase<T> 
    {
        protected readonly World World;

        [Inject]
        public TriggerApplierBase(World world)
        {
            World = world;
        }

        public bool TryApplyAsComponent(Entity entity, T triggerEventData)
        {
            if (triggerEventData is ITriggerEntityComponentData componentData)
            {
                componentData.Apply(entity, World);
                return true;
            }
            return false;
        }
    }
}
