using Scellecs.Morpeh;
using Unity.Collections;
using Unity.IL2CPP.CompilerServices;
using Unity.Jobs;
using Unity.Mathematics;
using ZE.MechBattle.Navigation;
using ZE.MechBattle.Units.Squads;
using ZE.Utils;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.FactionControls {

    public interface IHexCaptureStrategyData
    {
        bool IsDataApplicationRequired { get; }
        void Apply();
    }

    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class HexCaptureStrategyCalculationSystem : PausableSystem, IHexCaptureStrategyData
    {
        public bool IsDataApplicationRequired => _isJobScheduled;
        private bool _isJobScheduled = false;

        private Filter _strategiesFilter;
        private Filter _squadsFilter;
        private Stash<HexCaptureStrategyComponent> _captureStrategies;
        private Stash<PlayerAffiliationComponent> _affiliations;
        private Stash<HexCoordComponent> _hexCoords;
        private Stash<SquadComponent> _squadComponents;

        private NativeList<TargetPoint> _targetPointsArray;
        private NativeList<SquadData> _squadDataArray;
        private NativeList<PlayerJobSlice> _playersData;

        private readonly IEntitiesNavigationMap _navigationMap;
        private readonly SquadDecreeHandler _squadDecreeHandler;
        private readonly HexCaptureHandler _captureHandler;

        

        public HexCaptureStrategyCalculationSystem(
            SceneFlagsManager flags, 
            IEntitiesNavigationMap navigationMap, 
            SquadDecreeHandler squadDecreeHandler,
            HexCaptureHandler hexCaptureHandler) : base(flags)
        {
            _navigationMap = navigationMap;
            _squadDecreeHandler = squadDecreeHandler;
            _captureHandler = hexCaptureHandler;
        }

        public override void OnAwake()
        {
            _strategiesFilter = World.Filter
                .With<HexCaptureStrategyComponent>()
                .Build();

            _squadsFilter = World.Filter
                .With<SquadComponent>()
                .With<TriangularPosComponent>()
                .Build();

            _captureStrategies = World.GetStash<HexCaptureStrategyComponent>();
            _affiliations = World.GetStash<PlayerAffiliationComponent>();
            _hexCoords = World.GetStash<HexCoordComponent>();
            _squadComponents = World.GetStash<SquadComponent>();

#if UNITY_EDITOR
            if (FactionConstants.MAX_PLAYERS > 32) 
                UnityEngine.Debug.LogWarning("insufficient players mask volume");
#endif

            _targetPointsArray = new NativeList<TargetPoint>(initialCapacity: 32, Allocator.Persistent);
            _squadDataArray = new NativeList<SquadData>(initialCapacity: 32, Allocator.Persistent);
        }

        protected override void UnpausedUpdate(float deltaTime)
        {
           // UnityEngine.Debug.Log($"strategies: {_strategiesFilter.IsNotEmpty()}, squads: {_squadsFilter.IsNotEmpty()}");
            if (_strategiesFilter.IsEmpty() || _squadsFilter.IsEmpty())
                return;

            var playerTargetsMask = PrepareTargetsList();           
            if (playerTargetsMask == 0)
                return;

            var playerSquadsMask = PrepareSquadsList(playerTargetsMask);
            var resultingMask = playerSquadsMask & playerTargetsMask;
            if (resultingMask == 0)
                return;

            _playersData = ExtendNativeCollectionCommand.ExecuteIfNeeded(_playersData, math.countbits(resultingMask), Allocator.Persistent, clear: true);

            var prepareJob = new PrepareSquadAssignmentDataJob()
            {
                ValidPlayersMask = resultingMask,
                SquadDataArray = _squadDataArray,
                TargetPointsArray = _targetPointsArray,
                PlayersData = _playersData
            };

            var prepareJobHandle = prepareJob.Schedule(World.JobHandle);

            var assignJob = new AssignSquadTargetsParallelJob()
            {
                AllSquadsData = _squadDataArray.AsDeferredJobArray(),
                AllPointsData = _targetPointsArray.AsDeferredJobArray(),
                PlayersData = _playersData.AsDeferredJobArray()
            };
            World.JobHandle = assignJob.Schedule(_playersData, 1, prepareJobHandle);

            _isJobScheduled = true;
        }

        protected override void InternalDispose()
        {
            _playersData.Dispose();
            _targetPointsArray.Dispose();
            _squadDataArray.Dispose();
        }

        private int PrepareTargetsList() 
        {
            _targetPointsArray.Clear();

            var playerTargetsMask = 0;
            foreach (var strategyEntity in _strategiesFilter)
            {
                var playerKey = _affiliations.Get(strategyEntity).PlayerKey;
                var targetData = _captureStrategies.Get(strategyEntity);

                if (!_captureHandler.IsHexHostileToPlayer(targetData.HexCoord, playerKey))
                    continue;

                playerTargetsMask |= (1 << playerKey.Id);
                _targetPointsArray.Add(new() { HexCoord = targetData.HexCoord, PlayerKey = playerKey, Priority = targetData.Priority});
            }
            return playerTargetsMask;
        }

        private int PrepareSquadsList(int validPlayersMask)
        {
            _squadDataArray.Clear();

            var playerSquadsMask = 0;
            foreach (var squadEntity in _squadsFilter)
            {
                var playerKey = _affiliations.Get(squadEntity).PlayerKey;
                if ((validPlayersMask & (1 << playerKey.Id)) == 0)
                    continue;

                var isTargetDefined = _squadDecreeHandler.TryGetSquadMoveTargetHex(squadEntity, out var targetHexCoord);

                _squadDataArray.Add(new()
                {
                    IsTargetDefined = isTargetDefined,
                    TargetHex = targetHexCoord,
                    Position = _hexCoords.Get(squadEntity).Value,
                    UnitCount = _squadComponents.Get(squadEntity).MembersCount,
                    PlayerKey = playerKey,
                    SquadEntity = squadEntity
                });

                playerSquadsMask |= (1 << playerKey.Id);
            }
            return playerSquadsMask;
        }

        public void Apply()
        {
            for (var i = 0; i< _squadDataArray.Length;i++)
            {
                var data = _squadDataArray[i];
                if (!data.IsTargetDefined || World.IsDisposed(data.SquadEntity))
                    continue;

                var hexPos = new NavigationHexPosition(data.TargetHex, _navigationMap);
                _squadDecreeHandler.SetSquadMoveDecree(data.SquadEntity, hexPos.InnerRingTopValleyTriangle);
            }
            _isJobScheduled = false;
        }
    }
}