using System;
using Unity.Mathematics;
using UnityEngine;
using VContainer;

namespace ZE.MechBattle.Scenario
{
   
    internal class HexCapturedTriggerEvent : ITriggerEvent
    {
        private readonly int2 _hexCoord;
        private readonly PlayerKey _playerKey;
        private readonly HexCaptureHandler _captureHandler;

        public HexCapturedTriggerEvent(int2 hexCoord, PlayerKey playerKey, HexCaptureHandler hexCaptureHandler)
        {
            _hexCoord = hexCoord;
            _playerKey = playerKey;
            _captureHandler = hexCaptureHandler;
        }

        public bool IsInvoked => _captureHandler.IsHexCapturedByPlayer(_hexCoord, _playerKey);

        public void Dispose() { }

        public void Start() { }

        public void Stop() { }
    }

    [Serializable]
    internal class HexCapturedEventData : ITriggerEventData 
    {
        [SerializeField] private int2 _hexCoord;

        ITriggerEvent ITriggerEventData.Instantiate(TriggerConstructionProtocol protocol, IObjectResolver resolver) =>
            new HexCapturedTriggerEvent(_hexCoord, protocol.PlayerKey, resolver.Resolve<HexCaptureHandler>());
    }
}
