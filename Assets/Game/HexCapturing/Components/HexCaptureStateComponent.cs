using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace ZE.MechBattle.Ecs {
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct HexCaptureStateComponent : IComponent 
    {
        public PlayerKey ControllingPlayerKey;
        public float CaptureProgress;

        public readonly bool IsNeutral => ControllingPlayerKey == PlayerKey.Invalid;
        public readonly bool IsCompletelyCaptured => CaptureProgress == 1f;


        public static HexCaptureStateComponent Empty => new()
        {
            ControllingPlayerKey = PlayerKey.Invalid,
            CaptureProgress = 0f
        };
    }
}