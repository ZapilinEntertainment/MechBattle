using Scellecs.Morpeh;

namespace ZE.MechBattle.Scenario
{
    internal class TriggerActionsApplier : TriggerApplierBase<ITriggerActionData>
    {
        public TriggerActionsApplier(World world) : base(world)
        {
        }

        public void Apply(Entity entity, ITriggerActionData actionData)
        {
            if (TryApplyAsComponent(entity, actionData))
                return;
        }
    
    }
}
