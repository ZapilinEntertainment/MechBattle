using Scellecs.Morpeh;
using Unity.Mathematics;
using VContainer;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    public class HexCaptureHandler
    {
        private readonly IEntitiesNavigationMap _navigationMap;
        private readonly AffinityHandler _affinityHandler;
        private readonly Stash<HexCaptureStateComponent> _captureStates;

        [Inject]
        public HexCaptureHandler(IEntitiesNavigationMap entitiesNavigationMap, World world, AffinityHandler affinityHandler)
        {
            _navigationMap = entitiesNavigationMap;
            _affinityHandler = affinityHandler;

            _captureStates = world.GetStash<HexCaptureStateComponent>();
        }

        public bool IsHexCapturedByPlayer(int2 hexCoord, PlayerKey playerKey)
        {
            if (!_navigationMap.TryGetHexEntity(hexCoord, out var hexEntity))
                return false;

            var captureState = _captureStates.Get(hexEntity);
            return captureState.IsCompletelyCaptured && captureState.ControllingPlayerKey == playerKey;
        }


        public bool IsHexHostileToPlayer(int2 hexCoord, PlayerKey playerKey)
        {
            if (!_navigationMap.TryGetHexEntity(hexCoord, out var hexEntity))
                return false;

            var hexOwner = _captureStates.Get(hexEntity).ControllingPlayerKey;
            return _affinityHandler.ArePlayersHostile(hexOwner, playerKey);
        }
    }
}
