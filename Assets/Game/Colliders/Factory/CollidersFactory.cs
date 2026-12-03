using VContainer;
using Scellecs.Morpeh;
using ZE.MechBattle.Ecs;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle.Colliders
{

    // todo: applying collider by asking view should be removed completely  
    // by using ColliderSetupInfo and CollidersFactory
    // (atm entity has no collider until view is instanced)

    public class CollidersFactory
    {
        private readonly ICollidersManager _collidersPool;
        private readonly World _world;
        private readonly ColliderOwnityApplier _colliderOwnityApplier;
        private readonly TransformAspectHandler _transformAspectHandler;
        private readonly ViewSynchronizationApplier _viewSynchronizationApplier;

        private readonly Stash<ViewContainerComponent> _viewContainers;
        private readonly Stash<ParentEntityComponent> _parents;
        private readonly Stash<ColliderRegistrationComponent> _colliders;
        private readonly Stash<ColliderActivityRangeComponent> _activityRanges;
        private readonly Stash<ColliderActivityStatusComponent> _activityStatuses;
       
   

        [Inject]
        public CollidersFactory(
            ICollidersManager collidersPool,           
            ColliderOwnityApplier colliderOwnityApplier,
            World world,
            TransformAspectHandler transformAspectHandler,
            ViewSynchronizationApplier viewSynchronizationApplier)
        {
            _collidersPool = collidersPool;
            _colliderOwnityApplier = colliderOwnityApplier;
            _world = world;
            _transformAspectHandler = transformAspectHandler;
            _viewSynchronizationApplier = viewSynchronizationApplier;

            _viewContainers = world.GetStash<ViewContainerComponent>();
            _parents = world.GetStash<ParentEntityComponent>();
            _colliders = world.GetStash<ColliderRegistrationComponent>();
            _activityRanges = world.GetStash<ColliderActivityRangeComponent>();
            _activityStatuses = world.GetStash<ColliderActivityStatusComponent>();
        }

        public void BuildCollider(Entity ownerEntity, Entity hostEntity, ColliderSetupInfo setupInfo)
        {
            var data = _collidersPool.Get(setupInfo);

            var colliderEntity = _world.CreateEntity();
            _parents.Set(colliderEntity, new(hostEntity));
            _transformAspectHandler.InitializePositionAndRotationComponents(colliderEntity);
            _transformAspectHandler.SetLocalTransform(colliderEntity, setupInfo.LocalPosition, setupInfo.LocalRotation);

            _viewSynchronizationApplier.Apply(colliderEntity, data.collider, applyViewPosition: false, finalViewApplicationRequired: false);
            SyncComponentsCommand.Execute(colliderEntity, hostEntity, _viewContainers);

            var tableRegistrationKey = _colliderOwnityApplier.ApplyOwnity(ownerEntity, data.collider);
            _colliders.Add(colliderEntity, new(data.registrationKey, tableRegistrationKey));
            if (setupInfo.ActivityRadius > 0f && setupInfo.ActivityRadius < GameConstants.MAX_COLLIDER_DISABLE_DISTANCE)
            {
                _activityRanges.Add(colliderEntity, new(setupInfo.ActivityRadius));
                _activityStatuses.Add(colliderEntity, new() { CurrentActivity = false, NextActivity = false });
            }
            else
            {
                var hostPoint = _transformAspectHandler.GetPoint(hostEntity);
                data.collider.Transform.SetPositionAndRotation(hostPoint.pos, hostPoint.rot);
                data.collider.SwitchActivity(true);
            }
                
        }
    }
}
