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
        private Stash<SquadUpdatedTag> _squadUpdateTags;
        private Stash<UnitKeyComponent> _unitKeys;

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
            _squadUpdateTags = World.GetStash<SquadUpdatedTag>();
            _unitKeys = World.GetStash<UnitKeyComponent>();
        }

        public void OnUpdate(float deltaTime) 
        {
            if (!_assignmentData.IsApplicationRequired)
                return;

            _assignmentData.ApplyUnitsAssignment(this);
            _newlyDefinedSquads.Clear();
        }

        public void Dispose() { }

        public void AddToExistingSquad(UnitSquadAssignmentData unitAssignment)
        {
            _squadMemberComponents.Set(unitAssignment.UnitEntity, new(unitAssignment.SquadEntity, 0));
            _squadUpdateTags.Set(unitAssignment.SquadEntity);
            UnityEngine.Debug.Log($"added entity {unitAssignment.UnitEntity.Id} to squad {unitAssignment.SquadEntity.Id}");
        }

        public void AddToNewSquad(UnitSquadAssignmentData unitAssignment)
        {
            var groupId = unitAssignment.NewGroupIndex;
            if (!_newlyDefinedSquads.TryGetValue(groupId, out var squadEntity))
            {
                squadEntity = _squadFactory.Create(_unitKeys.Get(unitAssignment.UnitEntity).Key);
                _newlyDefinedSquads.Add(groupId, squadEntity);
                _squadUpdateTags.Add(squadEntity);
            }

            _squadMemberComponents.Set(unitAssignment.UnitEntity, new(squadEntity, -1));
        }
    }
}