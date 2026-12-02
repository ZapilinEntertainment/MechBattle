using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using TriInspector;

namespace ZE.MechBattle.Ecs {
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public readonly struct ConnectedPartRegistrationComponent : IComponent 
    {
        [ShowInInspector, ReadOnly] public readonly int RegistrationKey;
        public ConnectedPartRegistrationComponent(int key) => RegistrationKey = key;
    
    }
}