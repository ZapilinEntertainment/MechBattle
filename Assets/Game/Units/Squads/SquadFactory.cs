using Scellecs.Morpeh;
using VContainer;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    public class SquadFactory
    {
        private readonly World _world;
        private readonly StatesApplier _statesApplier;
        private readonly AffinityHandler _affinityHandler;

        private readonly Stash<SquadComponent> _squadComponents;
        private readonly Stash<PositionComponent> _positions;
        private readonly Stash<HexCoordComponent> _hexCoords;
        private readonly Stash<CalculateTrianglePositionTag> _calculateTrianglePosTags;
        private readonly Stash<CompositeTargetComponent> _compositeTargets;
        private readonly Stash<UseUnspecifiedTargetsTag> _useUnspecifiedTargets;
        private readonly Stash<PrimaryTargetingObjectTag> _primaryTargetingObject;
        private readonly Stash<GuardRadiusComponent> _guardRadius;
        private readonly Stash<UnitKeyComponent> _unitKeys;

        [Inject]
        public SquadFactory(World world, StatesApplier statesApplier, AffinityHandler affinityHandler)
        {
            _world = world;
            _statesApplier = statesApplier;
            _affinityHandler = affinityHandler;

            _squadComponents = _world.GetStash<SquadComponent>();
            _positions = _world.GetStash<PositionComponent>();
            _hexCoords = _world.GetStash<HexCoordComponent>();
            _calculateTrianglePosTags = _world.GetStash<CalculateTrianglePositionTag>();
            _compositeTargets = _world.GetStash<CompositeTargetComponent>();
            _useUnspecifiedTargets = _world.GetStash<UseUnspecifiedTargetsTag>();

            _primaryTargetingObject = _world.GetStash<PrimaryTargetingObjectTag>();
            _guardRadius = _world.GetStash<GuardRadiusComponent>();
            _unitKeys = _world.GetStash<UnitKeyComponent>();
        }

        public Entity Create(UnitKey unitKey, PlayerKey playerKey)
        {
            var squadEntity = _world.CreateEntity();
            _squadComponents.Add(squadEntity);
            _positions.Add(squadEntity);
            _hexCoords.Add(squadEntity);
            _calculateTrianglePosTags.Add(squadEntity);

            _compositeTargets.Add(squadEntity, new(CompositeTargetMode.Squad));
            _useUnspecifiedTargets.Add(squadEntity);

            _unitKeys.Add(squadEntity, new(unitKey));

            _statesApplier.ApplyState(squadEntity, BehaviourKey.Squad, StateKey.Idle, highPriority: true);

            _primaryTargetingObject.Add(squadEntity);

            _guardRadius.Add(squadEntity, new(GameConstants.SQUAD_GUARD_RADIUS));

            _affinityHandler.SetEntityPlayerAffinity(squadEntity, playerKey);
           
            return squadEntity;
        }
    
    }
}
