using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using VContainer;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class TransformDepthAssignSystem : ISystem 
    {
        public World World { get; set;}
        private Filter _filter;
        private Stash<TransformDepthComponent> _depths;
        private Stash<ParentEntityComponent> _parents;

        public void OnAwake() 
        {
            _filter = World.Filter
                .With<ParentEntityComponent>()
                .With<PositionComponent>()
                .Without<TransformDepthComponent>()
                .Build();

            _depths = World.GetStash<TransformDepthComponent>();
            _parents = World.GetStash<ParentEntityComponent>();

        }

        public void OnUpdate(float deltaTime) 
        {
            foreach (var entity in _filter)
            {
                var parent = _parents.Get(entity).Value;
                var parentDepthComponent = _depths.Get(parent, out var parentHasDepth);
                if (!parentHasDepth)
                {
                    _depths.Add(entity, new(0));
                }
                else
                {
                    _depths.Add(entity, new(parentDepthComponent.Value + 1));
                }
            }
        }

        public void Dispose()
        {

        }
    }
}