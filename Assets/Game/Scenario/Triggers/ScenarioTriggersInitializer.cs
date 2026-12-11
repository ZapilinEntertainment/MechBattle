using R3;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace ZE.MechBattle.Scenario
{
    internal class ScenarioTriggersInitializer : IPostInitializable
    {
        private readonly TriggersFactory _triggersFactory;
        private readonly LifetimeTrackingManager _lifetimeTrackingManager;
        private readonly PlayerTriggersList _triggersList;
        private readonly IPlayersList _playersList;

        [Inject]
        public ScenarioTriggersInitializer(
            TriggersFactory triggersFactory, 
            IPlayersList playersList, 
            LifetimeTrackingManager lifetimeTrackingManager,
            PlayerTriggersList triggersList)
        {
            _triggersFactory = triggersFactory;
            _playersList = playersList;
            _lifetimeTrackingManager = lifetimeTrackingManager;
            _triggersList = triggersList;
        }

        public void PostInitialize()
        {
            var scenarios = GameObject.FindObjectsByType<ScenarioTriggersDataContainer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if ((scenarios?.Length ?? 0) == 0)
                return;

            foreach (var scenarioConfig in scenarios)
            {
                var playerKey = scenarioConfig.PlayerKey;
                var playerEntity = _playersList.GetPlayerEntity(playerKey);
                var triggersList = _triggersList.GetOrCreateTriggersList(playerKey);

                foreach (var triggerData in scenarioConfig.Triggers)
                {
                    var trigger = _triggersFactory.Create(triggerData, playerKey);
                    triggersList.Add(trigger);
                }


                _lifetimeTrackingManager.AddToEntityLifetime(playerEntity, Disposable.Create(() => _triggersList.Remove(playerKey)));
            }

            foreach (var triggerList in _triggersList.Values)
            {
                foreach (var trigger in triggerList)
                {
                    trigger.Start();
                }
            }
        }
    }
}
