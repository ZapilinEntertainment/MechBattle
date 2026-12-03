using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using VContainer;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class CollidersRegistrationCeaseSystem : ICleanupSystem 
    {
        public World World { get; set;}
        private Filter _ownersFilter;
        private Filter _collidersFilter;
        private Stash<ColliderRegistrationComponent> _colliderRegistrations;
        private readonly CollidersTable _collidersTable;
        private readonly ICollidersManager _collidersManager;

        [Inject]
        public CollidersRegistrationCeaseSystem(CollidersTable collidersTable, ICollidersManager collidersManager)
        {
            _collidersTable = collidersTable;
            _collidersManager = collidersManager;
        }

        public void OnAwake() 
        {
            _ownersFilter = World.Filter
                .With<RegisteredCollidersOwnerTag>()
                .With<EntityDisposeTag>()
                .Build();

            _collidersFilter = World.Filter
                .With<ColliderRegistrationComponent>()
                .With<EntityDisposeTag>()
                .Build();

            _colliderRegistrations = World.GetStash<ColliderRegistrationComponent>();
        }

        public void OnUpdate(float deltaTime) 
        {
            foreach (var entity in _ownersFilter)
            {
                _collidersTable.UnregisterAllColliders(entity);
            }

            foreach (var entity in _collidersFilter)
            {
                var registration = _colliderRegistrations.Get(entity);
                _collidersManager.ReleaseById(registration.ManagerRegistrationKey);
                _collidersTable.UnregisterCollider(registration.TableRegistrationKey);
            }
        }

        public void Dispose()
        {

        }
    }
}