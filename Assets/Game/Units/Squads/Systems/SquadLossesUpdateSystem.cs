using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class SquadLossesUpdateSystem : ISystem 
    {
        public World World { get; set;}
        private Filter _filter;
        private Stash<SquadMemberComponent> _squadMembers;
        private Stash<SquadStructuralChangesTag> _changedTags;

        public void OnAwake() 
        {
            _filter = World.Filter
                .With<SquadMemberComponent>()
                .With<EntityDisposeTag>()
                .Build();

            _squadMembers = World.GetStash<SquadMemberComponent>();
            _changedTags = World.GetStash<SquadStructuralChangesTag>();
        }

        public void OnUpdate(float deltaTime) 
        {
            foreach (var entity in _filter)
            {
                var squadEntity = _squadMembers.Get(entity).SquadEntity;
                _changedTags.Set(squadEntity);
            }
        }

        public void Dispose() { }
    }
}