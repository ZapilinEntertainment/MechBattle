using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using Unity.Collections;
using Unity.IL2CPP.CompilerServices;
using Unity.Jobs;
using ZE.Utils;
using ZE.MechBattle.FactionControls;

namespace ZE.MechBattle.Ecs {
    public interface IFreeUnitsAssignmentData
    {
        bool IsApplicationRequired { get; }
        void ApplyUnitsAssignment(IFreeUnitsAssignmentApplier applier);
        void OnAssignmentApplied();
    }

    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class FreeUnitsAssignmentCalculationSystem : PausableSystem, IFreeUnitsAssignmentData
    {
        public bool IsApplicationRequired => _calculatingAssignmentCount != 0;

        private int _calculatingAssignmentCount = 0;

        private Filter _strategiesFilter;
        private Filter _squadsFilter;
        private Filter _freeUnitsFilter;

        private Stash<PlayerAffiliationComponent> _affiliations;
        private Stash<FreeUnitsStrategyComponent> _collectStrategies;
        private Stash<SquadComponent> _squadComponents;
        private Stash<UnitKeyComponent> _unitKeys;
        private Stash<TriangularPosComponent> _triangularPositions;

        private NativeArray<SquadRecruitmentRules> _rules;
        private NativeArray<UnitSquadAssignmentData> _unitAssignments;

        public FreeUnitsAssignmentCalculationSystem(SceneFlagsManager flags) : base(flags)
        {
        }

        public override void OnAwake()
        {
            _strategiesFilter = World.Filter
                .With<FreeUnitsStrategyComponent>()
                .With<PlayerAffiliationComponent>()
                .Build();

            _squadsFilter = World.Filter
                .With<SquadComponent>()
                .With<TriangularPosComponent>()
                .Build();

            _freeUnitsFilter = World.Filter
                .With<TriangularPosComponent>()
                .With<PlayerAffiliationComponent>()
                .With<UnitTag>()
                .Without<SquadMemberComponent>()
                .Build();

            _affiliations = World.GetStash<PlayerAffiliationComponent>();
            _collectStrategies = World.GetStash<FreeUnitsStrategyComponent>();
            _squadComponents = World.GetStash<SquadComponent>();
            _unitKeys = World.GetStash<UnitKeyComponent>();
            _triangularPositions = World.GetStash<TriangularPosComponent>();

            _rules = new(FactionConstants.MAX_PLAYERS, Allocator.Persistent);
        }

        protected override void UnpausedUpdate(float deltaTime)
        {
            //UnityEngine.Debug.Log($"strategies: {_strategiesFilter.IsNotEmpty()}, free units: {_freeUnitsFilter.IsNotEmpty()}");
            if (_strategiesFilter.IsEmpty() || _freeUnitsFilter.IsEmpty())
                return;

            for (var i = 0; i < _rules.Length; i++)
            {
                _rules[i] = default;
            }

            var combinedFlags = FreeUnitsActionsFlag.Nothing;
            foreach (var strategy in _strategiesFilter)
            {
                var playerAffinity = _affiliations.Get(strategy).PlayerKey;
                var strategyComponent = _collectStrategies.Get(strategy);

                var rules = new SquadRecruitmentRules(strategyComponent);
                _rules[playerAffinity.Id] = rules;
                combinedFlags |= (FreeUnitsActionsFlag)rules.ActionsFlags;
            }

            var nativeUnitsFilter = _freeUnitsFilter.AsNative();
            _unitAssignments = ExtendNativeCollectionCommand.ExecuteIfNeeded(_unitAssignments, nativeUnitsFilter.length, Allocator.Persistent);
            for (var i = 0; i < nativeUnitsFilter.length; i++)
            {
                _unitAssignments[i] = new(nativeUnitsFilter[i]);
            }
            var assignmentArray = _unitAssignments.GetSubArray(0, nativeUnitsFilter.length);

            var affiliationsNative = _affiliations.AsNative();
            var triangularPositionsNative = _triangularPositions.AsNative();

            var prevJobHandle = World.JobHandle;
            if (_squadsFilter.IsNotEmpty() && combinedFlags.HasFlag(FreeUnitsActionsFlag.AddUnitsToExistingSquad))
            {
                var addJob = new FreeUnitsSquadAssignmentJob()
                {
                    RecruitmentRules = _rules,
                    Affiliations = affiliationsNative,
                    SquadComponents = _squadComponents.AsNative(),

                    SquadsFilter = _squadsFilter.AsNative(),
                    FreeUnitsFilter = nativeUnitsFilter,
                    UnitKeys = _unitKeys.AsNative(),
                    TriangularPositions = triangularPositionsNative,

                    UnitAssignments = assignmentArray
                };
                prevJobHandle = addJob.Schedule(World.JobHandle);
            }

            if (combinedFlags.HasFlag(FreeUnitsActionsFlag.FormNewSquads))
            {
                var prepareSquadsJob = new NewSquadsDefineJob()
                {
                    Affiliations = affiliationsNative,
                    UnitAssignments = assignmentArray,
                    RecruitmentRules = _rules,
                    TriangularPositions = triangularPositionsNative
                };
                prevJobHandle = prepareSquadsJob.Schedule(prevJobHandle);
            }            
            
            World.JobHandle = prevJobHandle;
            _calculatingAssignmentCount = assignmentArray.Length;
            //UnityEngine.Debug.Log($"launched for {nativeUnitsFilter.length} free units");
        }

        public void ApplyUnitsAssignment(IFreeUnitsAssignmentApplier applier)
        {
            // not sharing / copying native containers between systems. Apply system just call this method
            if (_calculatingAssignmentCount == 0)
                return;

            for (var i = 0; i < _calculatingAssignmentCount; i++)
            {
                var unitAssignment = _unitAssignments[i];               
                switch (unitAssignment.AssignmentStatus)
                {
                    case UnitAssignmentStatus.AddToExistingSquad:
                        {
                            applier.AddToExistingSquad(unitAssignment);
                            break;
                        }
                    case UnitAssignmentStatus.CreateNewSquad:
                        {
                            applier.AddToNewSquad(unitAssignment);
                            break;
                        }
                }
            }
        }

        public void OnAssignmentApplied() => _calculatingAssignmentCount = 0;

        protected override void InternalDispose()
        {
            _rules.Dispose();
            _unitAssignments.Dispose();
        }
    }
}