using Scellecs.Morpeh;
using Unity.Mathematics;

namespace ZE.MechBattle
{
    public struct GroupUnitData
    {
        public Entity Entity;
        public float3 OriginalPos;
        public float3 ShiftedPos;
        public int GroupIndex;
        public int AssignmentArrayIndex;
    }
}
