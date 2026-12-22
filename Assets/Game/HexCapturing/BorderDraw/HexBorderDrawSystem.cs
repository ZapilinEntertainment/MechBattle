using R3;
using Scellecs.Morpeh;
using System.Collections.Generic;
using Unity.IL2CPP.CompilerServices;
using Unity.Mathematics;
using UnityEngine;
using ZE.MechBattle.HexCapturing;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class HexBorderDrawSystem : PausableSystem 
    {
        private Filter _updatedHexFilter;
        private Filter _hexFilter;
        private Stash<HexComponent> _hexComponents;
        private Stash<HexCaptureStateComponent> _captureStates;
        private Stash<HexCaptureConflictTag> _conflictTags;
        private int _currentIteration = 1;

        private readonly Dictionary<int2, HexBorderData> _borderData = new(120);
        private readonly List<int2> _clearList = new(4);
        private readonly LineDrawerFactory _lineDrawerFactory;
        private readonly List<LineDrawer> _lineDrawers = new(4);
        private readonly Material[] _materials;
        private readonly float _hexEdgeLength;
        private readonly FactionHandler _factionHandler;
        

        public HexBorderDrawSystem(
            SceneFlagsManager flags, 
            LineDrawerFactory lineDrawerFactory, 
            INavigationMap navigationMap,
            MaterialsDepot materialsDepot,
            FactionHandler factionHandler) : base(flags)
        {
            _lineDrawerFactory = lineDrawerFactory;
            _factionHandler = factionHandler;

            _hexEdgeLength = navigationMap.HexEdgeLength;

            _materials = new Material[3];
            if (materialsDepot.TryGetElement(MaterialKeys.BORDER_CAPTURED_MATERIAL, out var capturedMaterial))
                _materials[(int)HexBorderDrawMode.Captured] = capturedMaterial;
            if (materialsDepot.TryGetElement(MaterialKeys.BORDER_EXPANDING_MATERIAL, out var expandingMaterial))
                _materials[(int)HexBorderDrawMode.Expanding] = expandingMaterial;
            if (materialsDepot.TryGetElement(MaterialKeys.BORDER_CONFLICT_MATERIAL, out var conflictMaterial))
                _materials[(int)HexBorderDrawMode.Conflict] = conflictMaterial;
        }

        public override void OnAwake()
        {
            _hexFilter = World.Filter
                .With<HexCaptureStateComponent>()
                .Build();

            _updatedHexFilter = World.Filter
                .With<HexOwnerChangedTag>()
                .Build();

            _hexComponents = World.GetStash<HexComponent>();
            _captureStates = World.GetStash<HexCaptureStateComponent>();
            _conflictTags = World.GetStash<HexCaptureConflictTag>();
        }

        protected override void UnpausedUpdate(float deltaTime)
        {
            if (_updatedHexFilter.IsEmpty())
                return;

            UpdateBordersData();
            var zonesData = BorderLineConstructionLogic.Execute(_borderData);
            RedrawZones(zonesData);
        }

        protected override void InternalDispose()
        {
            base.InternalDispose();
            foreach (var lineDrawer in _lineDrawers)
            {
                if (lineDrawer == null)
                    continue;
                lineDrawer.Dispose();
            }
            _lineDrawers.Clear();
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
                {
                    mode = HexBorderDrawMode.Conflict;
                }                    
                else
                {
                    if (captureState.IsCompletelyCaptured)
                        mode = HexBorderDrawMode.Captured;
                    else
                        mode = HexBorderDrawMode.Expanding;
                }

                var key = new HexBorderDrawKey(captureState.ControllingPlayerKey, mode);
                _borderData[hexCoord] = new(key, _currentIteration);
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
            _lineDrawers.Clear();
            foreach (var zoneData in zonesData)
            {
                var lineDrawProtocol = HexBordersDrawDataPrepareLogic.GetBorderDrawProtocol(zoneData.Corners, _materials[(int)zoneData.DrawKey.BorderType], _hexEdgeLength);
                lineDrawProtocol.Color = _factionHandler.GetFactionColor(zoneData.DrawKey.PlayerKey);
                var drawer = _lineDrawerFactory.DrawLine(lineDrawProtocol);
                _lineDrawers.Add(drawer);
            }
        }

        
    }
}