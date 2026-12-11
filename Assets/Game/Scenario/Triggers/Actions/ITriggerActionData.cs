
using VContainer;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerActionData
    {
        ITriggerAction Instantiate(IObjectResolver resolver);
    
    }
}
