using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace ZE.MechBattle.Ecs {
    [System.Serializable]

    // Dispose tag will be shared from parent to all its children (regular behaviour)
    // use this component for other lifebind situations
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public readonly struct LifetimeBindComponent : IComponent 
    {
        public readonly Entity DependentEntity;

        public LifetimeBindComponent(Entity dependentEntity)
        {
            DependentEntity = dependentEntity;
        }
    
    }
}