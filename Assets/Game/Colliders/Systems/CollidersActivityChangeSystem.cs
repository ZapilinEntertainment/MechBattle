using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using VContainer;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class CollidersActivityChangeSystem : ISystem 
    {
        public World World { get; set;}
        private Filter _filter;
        private Stash<ColliderActivityStatusComponent> _activityStatuses;
        private Stash<ColliderRegistrationComponent> _registrations;
        private readonly ICollidersManager _collidersManager;

        [Inject]
        public CollidersActivityChangeSystem(ICollidersManager collidersManager)
        {
            _collidersManager = collidersManager;
        }

        public void OnAwake() 
        {
            _filter = World.Filter
                .With<ColliderActivityStatusComponent>()
                .With<ColliderRegistrationComponent>()
                .Build();

            _activityStatuses = World.GetStash<ColliderActivityStatusComponent>();
            _registrations = World.GetStash<ColliderRegistrationComponent>();
        }

        public void OnUpdate(float deltaTime) 
        {
            foreach (var entity in _filter)
            {
                ref var activityStatusComponent = ref _activityStatuses.Get(entity);
                if (activityStatusComponent.IsUpdateRequired)
                {
                    var registrationId = _registrations.Get(entity).ManagerRegistrationKey;
                    if (_collidersManager.TryGetCollider(registrationId, out var collider))
                    {
                        collider.SwitchActivity(activityStatusComponent.NextActivity);
                        activityStatusComponent.UpdateActivity();
                    }
                    else
                    {
                        _registrations.Remove(entity);
                        _activityStatuses.Remove(entity);
#if UNITY_EDITOR
                        UnityEngine.Debug.LogWarning($"entity {entity.Id} registration component contained invalid key");
#endif
                    }
                    
                }
            }
        }

        public void Dispose()
        {

        }
    }
}