using VContainer;
using Scellecs.Morpeh;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.Colliders
{

    // todo: applying collider by asking view should be removed completely  
    // by using ColliderSetupInfo and CollidersFactory
    // (atm entity has no collider until view is instanced)

    public class CollidersFactory
    {
        private readonly CollidersPool _collidersPool;
        private readonly ColliderOwnityApplier _colliderOwnityApplier;
        private readonly IViewContainerHandler _viewContainersHandler;
        private readonly Stash<ViewContainerComponent> _viewContainers;
       
   

        [Inject]
        public CollidersFactory(
            CollidersPool collidersPool,             
            ColliderOwnityApplier colliderOwnityApplier,
            IViewContainerHandler viewContainersHandler,
            World world)
        {
            _collidersPool = collidersPool;            
            _colliderOwnityApplier = colliderOwnityApplier;
            _viewContainersHandler = viewContainersHandler;

            _viewContainers = world.GetStash<ViewContainerComponent>();
        }

        public void BuildCollider(Entity ownerEntity, Entity hostEntity, ColliderSetupInfo setupInfo)
        {
            var collider = _collidersPool.Get(setupInfo);

            var containerComponent = _viewContainers.Get(hostEntity, out var haveViewContainer);
            if (haveViewContainer)
            {
                _viewContainersHandler.ConnectViewToContainer(hostEntity, containerComponent.Id, collider, setupInfo.LocalPosition, setupInfo.LocalRotation);
                _colliderOwnityApplier.ApplyOwnity(ownerEntity, collider);
            }
            else
            {
                throw new System.NotImplementedException();
            }           
        }
    
    }
}
