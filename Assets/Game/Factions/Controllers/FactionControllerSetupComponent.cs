using UnityEngine;

namespace ZE.MechBattle
{
    public class FactionControllerSetupComponent : MonoBehaviour
    {
        [field: SerializeField] public PlayerKey PlayerKey { get; private set; }
        [field: SerializeField, SerializeReference] public IFactionControlStrategy[] ControlStrategies { get; private set; }

    }
}
