using System;
using Unity.Mathematics;
using UnityEngine;
using VContainer;

namespace ZE.MechBattle.Scenario
{
   
    internal class HexCapturedTriggerEvent : ITriggerEvent
    {
        private readonly int2 _hexCoord;

        public HexCapturedTriggerEvent(int2 hexCoord)
        {
            _hexCoord = hexCoord;
        }

        public bool IsInvoked => throw new System.NotImplementedException();

        public void Dispose() { }
    }

    [Serializable]
    internal class HexCapturedEventData : ITriggerEventData 
    {
        [SerializeField] private int2 _hexCoord;

        ITriggerEvent ITriggerEventData.Instantiate(IObjectResolver resolver) =>
            new HexCapturedTriggerEvent(_hexCoord);
    }
}
