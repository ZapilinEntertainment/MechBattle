using Scellecs.Morpeh;
using System.Collections.Generic;
using Unity.IL2CPP.CompilerServices;
using Unity.Mathematics;
using ZE.MechBattle.HexCapturing;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class HexBorderDrawSystem : PausableSystem 
    {
        private Filter _hexFilter;
        private Stash<HexComponent> _hexComponents;
        private Stash<HexCaptureStateComponent> _captureStates;
        private Stash<HexCaptureConflictTag> _conflictTags;
        private bool _updateRequired = false;
        private int _currentIteration = 1;

        private readonly Dictionary<int2, HexBorderData> _borderData = new(120);
        private readonly List<int2> _clearList = new(4);

        public HexBorderDrawSystem(SceneFlagsManager flags) : base(flags)
        {
        }

        public override void OnAwake()
        {
            _hexFilter = World.Filter
                .With<HexCaptureStateComponent>()
                .Build();

            _hexComponents = World.GetStash<HexComponent>();
            _captureStates = World.GetStash<HexCaptureStateComponent>();
            _conflictTags = World.GetStash<HexCaptureConflictTag>();
        }

        protected override void UnpausedUpdate(float deltaTime)
        {
            if (!_updateRequired)
                return;

            UpdateBordersData();
            var zonesData = BorderLineConstructionLogic.Execute(_borderData);
            _updateRequired = false;
        }

        private void UpdateBordersData()
        {
            _currentIteration++;
            foreach (var entity in _hexFilter)
            {
                var captureState = _captureStates.Get(entity);
                if (captureState.IsNeutral)
                    continue;

                var hexCoord = _hexComponents.Get(entity).Coord;
                HexBorderDrawMode mode;

                if (_conflictTags.Has(entity))
                    mode = HexBorderDrawMode.Conflict;
                else if (captureState.IsCompletelyCaptured)
                    mode = HexBorderDrawMode.Captured;
                else
                    mode = HexBorderDrawMode.Capturing;

                if (_borderData.TryGetValue(hexCoord, out var borderData))
                {
                    var key = new HexBorderDrawKey(captureState.ControllingPlayerKey, mode);
                    _borderData[hexCoord] = new(key, _currentIteration);
                }
            }

            ClearOutdatedBordersData();
        }

        private void ClearOutdatedBordersData()
        {
            foreach (var border in _borderData)
            {
                if (border.Value.Iteration != _currentIteration)
                    _clearList.Add(border.Key);
            }

            foreach (var key in _clearList)
            {
                _borderData.Remove(key);
            }
            _clearList.Clear();
        }

        private void RedrawZones(IReadOnlyList<CapturedZoneBordersData> zonesData)
        {

        }
    }
}