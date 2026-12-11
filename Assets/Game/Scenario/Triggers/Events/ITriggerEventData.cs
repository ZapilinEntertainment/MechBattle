using VContainer;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerEventData
    {
        ITriggerEvent Instantiate(IObjectResolver resolver);
    
    }
}
