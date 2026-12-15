using VContainer;

namespace ZE.MechBattle.Scenario
{
    public interface ITriggerEventData
    {
        ITriggerEvent Instantiate(TriggerConstructionProtocol constructionProtocol, IObjectResolver resolver);
    
    }
}
