using Scellecs.Morpeh;

namespace ZE.MechBattle.Scenario
{
    internal class TriggerConditionsApplier : TriggerApplierBase<ITriggerConditionData>
    {
        public TriggerConditionsApplier(World world) : base(world)
        {
        }

        public void Apply(Entity entity, ITriggerConditionData data)
        {
            if (TryApplyAsComponent(entity, data))
                return;
        }
    
    }
}
