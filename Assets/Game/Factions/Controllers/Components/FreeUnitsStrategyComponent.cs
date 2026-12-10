using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using System;

namespace ZE.MechBattle.Ecs {
    [Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct FreeUnitsStrategyComponent : IComponent 
    {

        public int TriangleRadius;
        public int MaxUnitsInSquad;
        public int MinUnitsInSquad;
        public int Flags;

    }
}