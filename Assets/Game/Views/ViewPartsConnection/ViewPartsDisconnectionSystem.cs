using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using VContainer;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class ViewPartsDisconnectionSystem : ISystem 
    {
        public World World { get; set;}
        private Filter _filter;
        private Stash<ViewContainerComponent> _viewContainers;
        private readonly IViewContainerHandler _viewContainersHandler;

        [Inject]
        public ViewPartsDisconnectionSystem(IViewContainerHandler viewContainerHandler)
        {
            _viewContainersHandler = viewContainerHandler;
        }

        public void OnAwake() 
        {
            _filter = World.Filter
                .With<EntityDisposeTag>()
                .With<ViewContainerComponent>()
                .With<ViewPartConnectedTag>()
                .Build();

            _viewContainers = World.GetStash<ViewContainerComponent>();
        }

        public void OnUpdate(float deltaTime) 
        {
            foreach (var entity in _filter)
            {
                var viewContainerId = _viewContainers.Get(entity).Id;
                _viewContainersHandler.DisconnectAllViews(entity, viewContainerId);
            }
        }

        public void Dispose() { }
    }
}