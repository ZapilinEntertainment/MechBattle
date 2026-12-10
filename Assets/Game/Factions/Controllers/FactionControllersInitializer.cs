using Scellecs.Morpeh;
using System;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    public class FactionControllersInitializer : IInitializable
    {
        private readonly World _world;
        private readonly AffinityHandler _affinityHandler;
        private readonly ParentingRelationsApplier _parentingRelationsApplier;
        private readonly IPlayersList _playersList;
        private const int MAX_PLAYERS_COUNT = FactionConstants.MAX_PLAYERS;

        [Inject]
        public FactionControllersInitializer(
            World world, 
            AffinityHandler affinityHandler, 
            ParentingRelationsApplier parentingRelationsApplier, 
            IPlayersList playersList)
        {
            _world = world;
            _affinityHandler = affinityHandler;
            _parentingRelationsApplier = parentingRelationsApplier;
            _playersList = playersList;
        }

        public void Initialize()
        {
            var controllers = GameObject.FindObjectsByType<FactionControllerSetupComponent>(FindObjectsSortMode.None);
            Span<bool> playersList = stackalloc bool[MAX_PLAYERS_COUNT];
            foreach (var controller in controllers)
            {
                var playerId = controller.PlayerKey.Id;
                if (playerId < 0 || playerId > MAX_PLAYERS_COUNT)
                {
                    UnityEngine.Debug.LogError("invalid player id");
                    continue;
                }

                if (playersList[playerId] == true)
                {
                    UnityEngine.Debug.LogWarning("duplicated faction controller");
                    continue;
                }


                BuildFactionControllerEntity(controller, controller.PlayerKey);
            }
        }

        private void BuildFactionControllerEntity(FactionControllerSetupComponent factionController, PlayerKey playerKey)
        {
            var controllerEntity = _world.CreateEntity();
            _affinityHandler.SetEntityPlayerAffinity(controllerEntity, factionController.PlayerKey);

            var playerEntity = _playersList.GetPlayerEntity(playerKey);
            _parentingRelationsApplier.CreateSimpleParentingBond(playerEntity, controllerEntity);

            foreach (var strategy in factionController.ControlStrategies)
            {
                strategy.Apply(controllerEntity, _world, playerKey);
            }

            UnityEngine.Debug.Log($"added factions controls for player {factionController.PlayerKey.Id}");
        }
    }
}
