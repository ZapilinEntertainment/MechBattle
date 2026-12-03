using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace ZE.MechBattle.Ecs {
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public readonly struct ColliderRegistrationComponent : IComponent 
    {
        public readonly int ManagerRegistrationKey;
        public readonly int TableRegistrationKey;

        public ColliderRegistrationComponent(int managerRegistrationKey, int tableRegistrationKey)
        {
            ManagerRegistrationKey = managerRegistrationKey;
            TableRegistrationKey = tableRegistrationKey;
        }
    }
}