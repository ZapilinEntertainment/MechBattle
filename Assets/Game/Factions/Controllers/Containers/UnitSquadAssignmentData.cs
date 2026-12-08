using Scellecs.Morpeh;

namespace ZE.MechBattle
{
    public enum UnitAssignmentStatus : byte
    {
        Undefined,
        AddToExistingSquad,
        CreateNewSquad
    }

    public readonly struct UnitSquadAssignmentData
    {
        public readonly UnitAssignmentStatus AssignmentStatus;
        public readonly Entity UnitEntity;
        public readonly Entity SquadEntity;
        public readonly int NewGroupIndex;

        public UnitSquadAssignmentData(Entity unitEntity, Entity squadEntity)
        {
            AssignmentStatus = UnitAssignmentStatus.AddToExistingSquad;
            UnitEntity = unitEntity;
            SquadEntity = squadEntity;

            NewGroupIndex = default;
        }

        public UnitSquadAssignmentData(Entity unitEntity, int newGroupIndex)
        {
            AssignmentStatus = UnitAssignmentStatus.CreateNewSquad;
            UnitEntity = unitEntity;
            NewGroupIndex = newGroupIndex;

            SquadEntity = default;
        }

        public UnitSquadAssignmentData(Entity unitEntity)
        {
            AssignmentStatus = UnitAssignmentStatus.Undefined;
            UnitEntity = unitEntity;

            SquadEntity = default;
            NewGroupIndex = default;
        }
    }
}
