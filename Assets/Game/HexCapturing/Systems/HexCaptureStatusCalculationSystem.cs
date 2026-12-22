using System.Collections.Generic;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using Unity.Mathematics;
using VContainer;
using ZE.MechBattle.HexCapturing;

namespace ZE.MechBattle.Ecs {
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class HexCaptureStatusCalculationSystem : PausableSystem 
    {
        private Filter _captureUnitsFilter;
        private Filter _hexEntitiesFilter;

        private Stash<HexCoordComponent> _hexCoords;
        private Stash<PlayerAffiliationComponent> _affiliations;
        private Stash<CaptureBehaviourComponent> _capturePowerComponents;

        private Stash<HexCaptureStateComponent> _hexCaptureState;
        private Stash<HexComponent> _hexComponents;
        private Stash<HexOwnerChangedTag> _ownerChangedTag;
        private Stash<HexCaptureConflictTag> _conflictTags;

        private int _playersCount = 1;
        private readonly IPlayersList _playersList;
        private readonly Dictionary<HexDataKey, PlayerCapturePowers> _powersData = new(16);



        [Inject]
        public HexCaptureStatusCalculationSystem(SceneFlagsManager flags, IPlayersList playersList) : base(flags)
        {
            _playersList = playersList;
        }

        public override void OnAwake()
        {
            _captureUnitsFilter = World.Filter
                .With<CaptureBehaviourComponent>()
                .With<PlayerAffiliationComponent>()
                .With<HexCoordComponent>()
                .Without<EntityDisposeTag>()
                .Build();

            _hexCoords = World.GetStash<HexCoordComponent>();
            _affiliations = World.GetStash<PlayerAffiliationComponent>();
            _capturePowerComponents = World.GetStash<CaptureBehaviourComponent>();
            _ownerChangedTag = World.GetStash<HexOwnerChangedTag>();
            _conflictTags = World.GetStash<HexCaptureConflictTag>();


            _hexEntitiesFilter = World.Filter
                .With<HexComponent>()
                .Build();

            _hexCaptureState = World.GetStash<HexCaptureStateComponent>();
            _hexComponents = World.GetStash<HexComponent>();
        }

        protected override void UnpausedUpdate(float deltaTime)
        {
            if (_captureUnitsFilter.IsEmpty() || _hexEntitiesFilter.IsEmpty())
                return;

            CalculatePlayerCaptureValues();
            UpdateHexCaptureStatuses(deltaTime);

            _powersData.Clear();
        }

        private void CalculatePlayerCaptureValues()
        {
            _playersCount = _playersList.Count;

            foreach (var unit in _captureUnitsFilter)
            {
                var captureBehaviour = _capturePowerComponents.Get(unit).Value;
                switch(captureBehaviour.Type)
                {
                    case CaptureBehaviourType.CanCapture:
                        {
                            AddActiveCapturePower(unit, captureBehaviour.Value);
                            break;
                        }
                    case CaptureBehaviourType.ResistCapturing:
                        {
                            AddResistCapturePower(unit, captureBehaviour.Value);
                            break;
                        }
                    default: continue;
                }
            }
        }

        private (HexDataKey Key, PlayerCapturePowers Data) GetCaptureContext(Entity unit)
        {
            var hexCoord = _hexCoords.Get(unit).Value;
            var playerKey = _affiliations.Get(unit).PlayerKey;
            var dataKey = new HexDataKey(hexCoord, playerKey);

            _powersData.TryGetValue(dataKey, out var capData);
            return (dataKey, capData);
        }

        private void AddActiveCapturePower(Entity unit, float value)
        {
            var (key, data) = GetCaptureContext(unit);
            data.ActiveCapturePower += value;
            _powersData[key] = data;
        }

        private void AddResistCapturePower(Entity unit, float value)
        {
            var (key, data) = GetCaptureContext(unit);
            data.ResistPower += value;
            _powersData[key] = data;
        }



        private void UpdateHexCaptureStatuses(float deltaTime)
        {
            foreach (var hexEntity in _hexEntitiesFilter)
            {
                var hexCoord = _hexComponents.Get(hexEntity).Coord;
                var situation = PrepareHexCaptureSituationLogic.Execute(hexCoord, _playersCount, _powersData);
                var maxPowerfulPlayerExists = situation.MaxPowerfulPlayer.IsValid;

                ref var captureStateComponent = ref _hexCaptureState.Get(hexEntity);
                var currentHexOwner = captureStateComponent.ControllingPlayerKey;
                var currentOwnerExists = !captureStateComponent.IsNeutral;

                var ownerChanged = false;
                var conflict = false;

                if (maxPowerfulPlayerExists)
                {
                    var maxPowerfulPlayerIsHexOwner = currentHexOwner == situation.MaxPowerfulPlayer;
                    if (currentOwnerExists && !maxPowerfulPlayerIsHexOwner)
                    {
                        float captureSpeed;
                        float limit;

                        if (_powersData.TryGetValue(new(hexCoord, currentHexOwner), out var ownerPowerData))
                        {
                            // capture from existing and presented player
                            conflict = true;
                            captureSpeed = GetCaptureSpeed(situation.MaxPowerfulPlayerPowers, ownerPowerData, out var captureLimit) * CaptureConstants.FIGHT_CAPTURE_SPEED_CF;
                            limit = 1f - captureLimit;
                        }
                        else
                        {
                            // decap without fight
                            captureSpeed = situation.MaxPowerfulPlayerPowers.EmptyHexCapturePower;
                            limit = 0f;
                            
                        }

                        ownerChanged = DoDecap(ref captureStateComponent, captureSpeed, limit, deltaTime);
                    }
                    else
                    {
                        var alreadyFullyControlHex = currentOwnerExists & maxPowerfulPlayerIsHexOwner & captureStateComponent.IsCompletelyCaptured;
                        // do not skip here - powers balance can change in calculations below

                        // capture neutral or abandoned hex
                        float captureSpeed;
                        float limit;
                        if (situation.SecondPowerfulPlayer.IsValid)
                        {
                            captureSpeed = GetCaptureSpeed(situation.MaxPowerfulPlayerPowers, situation.SecondPlayerPowers, out limit) * CaptureConstants.FIGHT_CAPTURE_SPEED_CF;
                        }
                        else
                        {
                            captureSpeed = situation.MaxPowerfulPlayerPowers.EmptyHexCapturePower;
                            limit = 1f;
                        }

                        var captured = DoCaptureProgress(ref captureStateComponent, situation.MaxPowerfulPlayer, captureSpeed, limit, deltaTime);
                        ownerChanged = !alreadyFullyControlHex & captured | (!maxPowerfulPlayerIsHexOwner);
                    }
                }
                else
                {
                    var decapNeeded = captureStateComponent.CaptureProgress != 0f || currentOwnerExists;
                    if (decapNeeded && DoDecap(ref captureStateComponent, CaptureConstants.EMPTY_HEX_DECAP_SPEED, 0f, deltaTime))
                    {
                        ownerChanged = true;
                    }
                }                

                if (ownerChanged)
                {
                    _ownerChangedTag.Set(hexEntity);
                   // UnityEngine.Debug.Log("owner changed");
                }
                   

                if (conflict)
                    _conflictTags.Set(hexEntity);
            }
        }

        private float GetCaptureSpeed(PlayerCapturePowers attackerPowers, PlayerCapturePowers defenderPowers, out float captureLimit)
        {
            var totalPowers = attackerPowers.TotalPower + defenderPowers.TotalPower;
            captureLimit = (1f - defenderPowers.ResistPower / totalPowers);
            return (attackerPowers.ActiveCapturePower - defenderPowers.ActiveCapturePower);
        }

       

        private void MarkHexAsClear(ref HexCaptureStateComponent component)
        {
            component.CaptureProgress = 0f;
            component.ControllingPlayerKey = PlayerKey.Invalid;
        }

        private bool DoCaptureProgress(ref HexCaptureStateComponent component, PlayerKey playerKey, float step, float limit, float dt)
        {
            step = math.clamp(step, 0f, CaptureConstants.MAX_CAPTURE_SPEED);
            component.ControllingPlayerKey = playerKey;
            component.CaptureProgress = MathExtensions.MoveTowards(component.CaptureProgress, limit, step * dt);            
            return component.IsCompletelyCaptured;
        }

        private bool DoDecap(ref HexCaptureStateComponent component, float step, float limit, float dt)
        {
            step = math.clamp(step, 0f, CaptureConstants.MAX_DECAP_SPEED);
            component.CaptureProgress = MathExtensions.MoveTowards(component.CaptureProgress, limit, step * dt);           
            if (component.CaptureProgress == 0f)
            {
                MarkHexAsClear(ref component);
                return true;
            }

            return false;
                
        }
    }
}