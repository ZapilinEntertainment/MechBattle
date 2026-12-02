using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using TriInspector;

namespace ZE.MechBattle.Ecs {
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public readonly struct TransformDepthComponent : IComponent 
    {
        [ShowInInspector, ReadOnly] public readonly int Value;
        public TransformDepthComponent(int value) => Value = value;
    }
}