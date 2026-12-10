using Scellecs.Morpeh;
using System.Collections.Generic;
using Unity.IL2CPP.CompilerServices;
using VContainer;

namespace ZE.MechBattle.Ecs {
    public interface IFreeUnitsAssignmentApplier
    {
        void AddToExistingSquad(UnitSquadAssignmentData unitAssignment);
        void AddToNewSquad(UnitSquadAssignmentData unitAssignment);
    }

    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class FreeUnitsAssignmentApplySystem : ISystem, IFreeUnitsAssignmentApplier
    {
        public World World { get; set;}
        private Stash<SquadMemberComponent> _squadMemberComponents;
        private Stash<SquadStructuralChangesTag> _squadStructuralUpdateTags;
        private Stash<UnitKeyComponent> _unitKeys;
        private Stash<PlayerAffiliationComponent> _playerAffiliations;

        private readonly IFreeUnitsAssignmentData _assignmentData;
        private readonly Dictionary<int, Entity> _newlyDefinedSquads = new(4);
        private readonly SquadFactory _squadFactory;

        [Inject]
        public FreeUnitsAssignmentApplySystem(IFreeUnitsAssignmentData assignmentData, SquadFactory squadFactory)
        {
            _assignmentData = assignmentData;
            _squadFactory = squadFactory;
        }

        public void OnAwake() 
        {
            _squadMemberComponents = World.GetStash<SquadMemberComponent>();
            _squadStructuralUpdateTags = World.GetStash<SquadStructuralChangesTag>();
            _unitKeys = World.GetStash<UnitKeyComponent>();
            _playerAffiliations = World.GetStash<PlayerAffiliationComponent>();
        }

        public void OnUpdate(float deltaTime) 
        {
            if (!_assignmentData.IsApplicationRequired)
                return;

            _assignmentData.ApplyUnitsAssignment(this);
            _newlyDefinedSquads.Clear();
            _assignmentData.OnAssignmentApplied();
        }

        public void Dispose() { }

        public void AddToExistingSquad(UnitSquadAssignmentData unitAssignment)
        {
            _squadMemberComponents.Set(unitAssignment.UnitEntity, new(unitAssignment.SquadEntity, 0));
            _squadStructuralUpdateTags.Set(unitAssignment.SquadEntity);
           // UnityEngine.Debug.Log($"added entity {unitAssignment.UnitEntity.Id} to squad {unitAssignment.SquadEntity.Id}");
        }

        public void AddToNewSquad(UnitSquadAssignmentData unitAssignment)
        {
            var groupId = unitAssignment.NewGroupIndex;
            if (!_newlyDefinedSquads.TryGetValue(groupId, out var squadEntity))
            {
                var unitEntity = unitAssignment.UnitEntity;
                squadEntity = _squadFactory.Create(
                    _unitKeys.Get(unitEntity).Key,
                    _playerAffiliations.Get(unitEntity).PlayerKey
                    );
                _newlyDefinedSquads.Add(groupId, squadEntity);
                _squadStructuralUpdateTags.Add(squadEntity);

               // UnityEngine.Debug.Log($"created new squad: unit {unitAssignment.UnitEntity.Id}, squad: {squadEntity.Id}, group: {groupId}");
            }

            _squadMemberComponents.Set(unitAssignment.UnitEntity, new(squadEntity, -1));
        }
    }
}