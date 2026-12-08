using Scellecs.Morpeh;
using Scellecs.Morpeh.Native;
using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using ZE.MechBattle.Ecs;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle.FactionControls
{
    [BurstCompile]
    public struct FreeUnitsSquadAssignmentJob : IJob
    {
        [ReadOnly] public NativeFilter SquadsFilter;
        [ReadOnly] public NativeFilter FreeUnitsFilter;
        [ReadOnly] public NativeArray<SquadRecruitmentRules> RecruitmentRules;

        [ReadOnly] public NativeStash<TriangularPosComponent> TriangularPositions;
        [ReadOnly] public NativeStash<SquadComponent> SquadComponents;
        [ReadOnly] public NativeStash<PlayerAffiliationComponent> Affiliations;
        [ReadOnly] public NativeStash<UnitKeyComponent> UnitKeys;

        [WriteOnly] public NativeArray<UnitSquadAssignmentData> UnitAssignments;

        private const int ADD_UNITS_FLAG = (int)FreeUnitsActionsFlag.AddUnitsToExistingSquad;

        private struct UnitInfo
        {
            public bool IsRecruited;
            public Entity Entity;
            public IntTriangularPos Tripos;
            public PlayerKey PlayerKey;
            public UnitKey UnitKey;
        }

        private struct CandidateInfo : IComparable<CandidateInfo>
        {
            public readonly Entity Entity;
            public readonly int Distance;
            public readonly int Index;

            public CandidateInfo(Entity entity, int distance, int index)
            {
                Entity = entity;
                Distance = distance;
                Index = index;
            }

            public readonly int CompareTo(CandidateInfo other) => Distance.CompareTo(other.Distance);
        }

        public void Execute()
        {
            var unitsList = new NativeArray<UnitInfo>(FreeUnitsFilter.length, Allocator.Temp);
            for (var j = 0; j < FreeUnitsFilter.length; j++)
            {
                var unitEntity = FreeUnitsFilter[j];
                unitsList[j] = new()
                {
                    Entity = unitEntity,
                    Tripos = TriangularPositions.Get(unitEntity).Value,
                    PlayerKey = Affiliations.Get(unitEntity).PlayerKey,
                    UnitKey = UnitKeys.Get(unitEntity).Key
                };
            }

            var candidatesList = new NativeList<CandidateInfo>(unitsList.Length, Allocator.Temp);
            var squadsCount = SquadsFilter.length;
            for (var i = 0; i < squadsCount; i++)
            {
                var squadEntity = SquadsFilter[i];
                var membersCount = SquadComponents.Get(squadEntity).MembersCount;
                var squadAffinity = Affiliations.Get(squadEntity).PlayerKey;
                var ruleset = RecruitmentRules[squadAffinity.Id];
                if (!ruleset.IsValid || (ruleset.ActionsFlags & ADD_UNITS_FLAG) != ADD_UNITS_FLAG)
                    continue;

                var freeSlots = ruleset.MaxUnitsPerSquad - membersCount;
                if (freeSlots <= 0)
                    continue;

                // prepare candidates list
                var squadTripos = TriangularPositions.Get(squadEntity).Value;

                var requiredUnitKey = UnitKeys.Get(squadEntity).Key;

                for (var j = 0; j < unitsList.Length; j++)
                {
                    var unitData = unitsList[j];
                    if (unitData.IsRecruited || unitData.PlayerKey != squadAffinity || unitData.UnitKey != requiredUnitKey)
                        continue;

                    var distance = TriangularMath.CalculateDistance(unitData.Tripos, squadTripos);
                    if (distance > ruleset.CandidatesSearchTriangularRadius)
                        continue;

                    candidatesList.AddNoResize(new(unitData.Entity, distance, j));
                }
                if (candidatesList.Length == 0)
                    continue;

                // iterate over candidates
                candidatesList.Sort();
                var count = math.min(candidatesList.Length, freeSlots);
                for (var k = 0; k < count; k++)
                {
                    var candidateData = candidatesList[k];
                    UnitAssignments[candidateData.Index] = new(unitEntity: candidateData.Entity, squadEntity: squadEntity);

                    var unitData = unitsList[candidateData.Index];
                    unitData.IsRecruited = true;
                    unitsList[candidateData.Index] = unitData;
                }

                candidatesList.Clear();
            }
        }
    }
}
