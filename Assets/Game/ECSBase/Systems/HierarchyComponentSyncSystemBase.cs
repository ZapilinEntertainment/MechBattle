using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace ZE.MechBattle.Ecs
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]

    // share parent component with whole hierarchy (set on EVERY children entity)
    // for one-step child sync use SyncTagWithParentSystem
    public abstract class HierarchyComponentSyncSystemBase<T> : ISystem
        where T : struct, IComponent
    {
        public World World { get; set; }
        protected Filter _childFilters;
        protected Filter _componentsFilter;
        protected Stash<ParentEntityComponent> _parents;
        protected Stash<T> _componentsStash;
        abstract protected T SyncValue { get; }

        public void OnAwake()
        {
            _childFilters = World.Filter
                .With<ParentEntityComponent>()
                .Without<EntityDisposeTag>()
                .Build();

            _componentsFilter = World.Filter
                .With<T>()
                .Build();

            _parents = World.GetStash<ParentEntityComponent>();
            _componentsStash = World.GetStash<T>();
        }

        public void OnUpdate(float deltaTime)
        {
            if (_childFilters.IsEmpty() || _componentsFilter.IsEmpty())
                return;

            SyncHierarchyComponentsCommand.Execute<T>(_childFilters, _parents, _componentsStash, SyncValue);
        }

        public void Dispose() { }
    }
}