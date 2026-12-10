using Scellecs.Morpeh;
using System;
using Unity.IL2CPP.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

namespace ZE.MechBattle.Ecs {
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct HexCaptureStrategyComponent : IComponent, IComparable<HexCaptureStrategyComponent> 
    {
        public int2 HexCoord;
        [Tooltip("higher value = higher priority")]public int Priority;

        public HexCaptureStrategyComponent(int2 hexCoord, int priority)
        {
            HexCoord = hexCoord;
            Priority = priority;
        }

        public readonly int CompareTo(HexCaptureStrategyComponent other) => Priority.CompareTo(other.Priority);
    }
}