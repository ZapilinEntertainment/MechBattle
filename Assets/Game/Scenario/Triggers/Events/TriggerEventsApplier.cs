using Scellecs.Morpeh;

namespace ZE.MechBattle.Scenario
{
    internal class TriggerEventsApplier : TriggerApplierBase<ITriggerEventData>
    {
        public TriggerEventsApplier(World world) : base(world)
        {
        }

        public void Apply(Entity entity, ITriggerEventData triggerEventData)
        {
            if (TryApplyAsComponent(entity, triggerEventData))
                return;
        }
    
    }
}
