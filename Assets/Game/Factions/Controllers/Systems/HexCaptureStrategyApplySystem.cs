using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using VContainer;

namespace ZE.MechBattle.FactionControls {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class HexCaptureStrategyApplySystem : ISystem 
    {
        public World World { get; set;}
        private IHexCaptureStrategyData _captureData;

        [Inject]
        public HexCaptureStrategyApplySystem(IHexCaptureStrategyData hexCaptureStrategy)
        {
            _captureData = hexCaptureStrategy;
        }

        public void OnAwake() 
        {

        }

        public void OnUpdate(float deltaTime) 
        {
            if (_captureData.IsDataApplicationRequired)
                _captureData.Apply();
        }

        public void Dispose()
        {

        }
    }
}