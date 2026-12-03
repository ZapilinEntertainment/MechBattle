using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace ZE.MechBattle.Ecs {
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct ColliderActivityStatusComponent : IComponent 
    {
        public bool CurrentActivity;
        public bool NextActivity;

        public readonly bool IsUpdateRequired => CurrentActivity != NextActivity;
        public void UpdateActivity() => CurrentActivity = NextActivity;

    }
}