using Scellecs.Morpeh;
using System;
using Unity.IL2CPP.CompilerServices;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class SceneStopSystem : PausableSystem
    {
        private bool _anyFlagPresented;
        private IDisposable _subscription;
        private readonly SceneFlagsManager _sceneFlagsManager;
        private readonly ISceneController _sceneController;

        public SceneStopSystem(SceneFlagsManager flags, ISceneController sceneController) : base(flags)
        {
            _sceneFlagsManager = flags;
            _sceneController = sceneController;
            _subscription = _sceneFlagsManager.Subscribe<SceneEndFlag>(x => _anyFlagPresented = x);
        }

        public override void OnAwake() { }

        protected override void UnpausedUpdate(float deltaTime)
        {
            if (!_anyFlagPresented)
                return;

            var flags = _sceneFlagsManager.GetFlagsSnapshot<SceneEndFlag>();
            if (flags.Length != 1)
                Array.Sort(flags);


            var endMode = flags[0].Mode;
            _sceneController.OnSceneShouldEnd(endMode);
        }

        protected override void InternalDispose()
        {
            base.InternalDispose();
            _subscription.Dispose();
        }
    }
}