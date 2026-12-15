using VContainer;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerConditionData
    {
        ITriggerCondition Instantiate(IObjectResolver resolver);
    
    }
}
