using Scellecs.Morpeh;
using System.Collections.Generic;
using Unity.IL2CPP.CompilerServices;
using Unity.Mathematics;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    // change entities owner if they are capturable and hex owner is changed
    public sealed class EntitiesCaptureSystem : PausableSystem 
    {
        private Filter _recaptureHexFilter;
        private Filter _capturableEntities;
        private Stash<HexComponent> _hexComponents;
        private Stash<HexCoordComponent> _hexCoords;
        private Stash<HexCaptureStateComponent> _hexCaptureState;
        private readonly AffinityHandler _affinityHandler;
        private readonly Dictionary<int2, PlayerKey> _updatedHexList = new(8);

        public EntitiesCaptureSystem(SceneFlagsManager flags, AffinityHandler affinityHandler) : base(flags)
        {
            _affinityHandler = affinityHandler;
        }

        public override void OnAwake()
        {
            _recaptureHexFilter = World.Filter
                .With<HexOwnerChangedTag>()
                .Build();

            _capturableEntities = World.Filter
                .With<CapturableEntityTag>()
                .Without<EntityDisposeTag>()
                .Build();

            _hexComponents = World.GetStash<HexComponent>();
            _hexCoords = World.GetStash<HexCoordComponent>();
            _hexCaptureState = World.GetStash<HexCaptureStateComponent>();
        }


        protected override void UnpausedUpdate(float deltaTime)
        {
            if (_recaptureHexFilter.IsEmpty())
                return;

            foreach (var hexEntity in _recaptureHexFilter)
            {
                var playerKey = _hexCaptureState.Get(hexEntity).ControllingPlayerKey;
                var hexCoord = _hexComponents.Get(hexEntity).Coord;

                _updatedHexList.Add(hexCoord, playerKey);


                //if (playerId == -1)
                //    UnityEngine.Debug.Log($"{hexCoord} decaptured");
                //else
                //    UnityEngine.Debug.Log($"{hexCoord} captured by {playerId}");

            }

            foreach (var capturableEntity in _capturableEntities)
            {
                var coord = _hexCoords.Get(capturableEntity).Value;
                if (_updatedHexList.TryGetValue(coord, out var playerKey))
                {
                    _affinityHandler.SetEntityPlayerAffinity(capturableEntity, playerKey);
                }
                    
            }

            _updatedHexList.Clear();
        }
    }
}