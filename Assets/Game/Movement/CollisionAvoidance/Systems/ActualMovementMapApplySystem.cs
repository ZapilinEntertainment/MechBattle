using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using VContainer;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class ActualMovementMapApplySystem : PausableSystem 
    {
        private readonly IMovementMapUpdateData _movementMap;

        [Inject]
        public ActualMovementMapApplySystem(IMovementMapUpdateData actualMovementMap, SceneFlagsManager sceneFlagsManager) : base(sceneFlagsManager)
        {
            _movementMap = actualMovementMap;
        }

        public override void OnAwake() { }

        protected override void UnpausedUpdate(float deltaTime)
        {
            _movementMap.ApplyActualMovementData();
        }
    }
}