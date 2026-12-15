using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class LifetimeBindCheckSystem : ISystem 
    {
        public World World { get; set;}
        private Filter _filter;
        private Stash<EntityDisposeTag> _disposedTags;
        private Stash<LifetimeBindComponent> _binds;

        public void OnAwake() 
        {
            _filter = World.Filter.With<LifetimeBindComponent>().With<EntityDisposeTag>().Build();
            _disposedTags = World.GetStash<EntityDisposeTag>();
            _binds = World.GetStash<LifetimeBindComponent>();
        }

        public void OnUpdate(float deltaTime) 
        {
            foreach (var entity in _filter)
            {
                var dependentEntity = _binds.Get(entity).DependentEntity;
                if (!World.IsDisposed(dependentEntity))
                {
                    _disposedTags.Add(dependentEntity);
                }
            }
        }

        public void Dispose()
        {

        }
    }
}