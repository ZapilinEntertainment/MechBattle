using Unity.Collections;
using Unity.Burst;
using Unity.Jobs;
using Unity.Mathematics;
using Scellecs.Morpeh.Native;
using ZE.MechBattle.Ecs;
using Scellecs.Morpeh;
using System;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle.FactionControls {
    [BurstCompile]
    public struct NewSquadsDefineJob : IJob 
    {
        [ReadOnly] public NativeArray<SquadRecruitmentRules> RecruitmentRules;        
        [ReadOnly] public NativeStash<TriangularPosComponent> TriangularPositions;
        [ReadOnly] public NativeStash<PlayerAffiliationComponent> Affiliations;

        public NativeArray<UnitSquadAssignmentData> UnitAssignments;

        private const float SHIFT_EPSILON_SQ = 0.0001f;
        private const float ANCHOR_EPSILON_SQ = 1f;

        private struct CandidateData
        {
            public Entity Entity;
            public PlayerKey PlayerKey;
            public int AssignmentArrayIndex;
        }

        private struct UnitData
        {
            public Entity Entity;
            public float3 OriginalPos;
            public float3 ShiftedPos;
            public int GroupIndex;
            public int AssignmentArrayIndex;
        }

        public void Execute()
        {
            // 1. check if any unassigned units exists and prepare list
           
            var playersCount = RecruitmentRules.Length;
            Span<int> unitsCountByPlayerId = stackalloc int[playersCount];
            var candidatesList = CalculateUnassignedUnitsCount(UnitAssignments.Length, playersCount, unitsCountByPlayerId, Affiliations);

            if (candidatesList.Length== 0)
                return;

            // 2. check if units enough for forming squad (for at least one player)
            if (CheckIfUnitsEnoughForSquadFormation(playersCount, unitsCountByPlayerId, out var playerSquadFormationPossibilityMask, out var suitableUnitsCount))
                return;

            // 2. iterate over each player's units
            var playerUnitsData = new NativeList<UnitData>(suitableUnitsCount, Allocator.Temp);
            for (var playerId = 0; playerId < playersCount; playerId++)
            {
                if ((playerSquadFormationPossibilityMask & (1 << playerId)) == 0)
                    continue;

                var playerKey = new PlayerKey(playerId);
                var recruitmentRules = RecruitmentRules[playerKey.Id];
                if (!recruitmentRules.ActionsFlags.HasFlag(FreeUnitsActionsFlag.FormNewSquads))
                    continue;

                PreparePlayerUnitsData(candidatesList, playerUnitsData, playerKey, TriangularPositions);

                var searchRadius = (float)recruitmentRules.CandidatesSearchTriangularRadius;
                DoMeanShift(playerUnitsData, searchRadius);

                var groupsCount = CalculateGroups(playerUnitsData, recruitmentRules.MinUnitsPerSquad, recruitmentRules.MaxUnitsPerSquad);
                if (groupsCount != 0)
                    ChangeAssignmentStatus(playerUnitsData, UnitAssignments);
            }
        }

        private readonly NativeList<CandidateData> CalculateUnassignedUnitsCount(
            int capacity, 
            int playersCount, 
            Span<int> unitsCountByPlayerId, 
            NativeStash<PlayerAffiliationComponent> affiliationsStash)
        {
            for (var i = 0; i < playersCount; i++)
            {
                unitsCountByPlayerId[i] = 0;
            }

            var candidatesList = new NativeList<CandidateData>(capacity, Allocator.Temp);
            for (var i = 0; i < UnitAssignments.Length; i++)
            {
                var data = UnitAssignments[i];
                if (data.AssignmentStatus == UnitAssignmentStatus.Undefined)
                {
                    var entity = data.UnitEntity;
                    var playerKey = affiliationsStash.Get(entity).PlayerKey;
                    candidatesList.AddNoResize(new()
                    {
                        Entity = entity,
                        PlayerKey = playerKey,
                        AssignmentArrayIndex = i
                    });
                    unitsCountByPlayerId[playerKey.Id]++;
                }
            }

            return candidatesList;
        }

        private readonly bool CheckIfUnitsEnoughForSquadFormation(int playersCount, Span<int> unitsCountByPlayerId, out int playerSquadsFormationMask, out int suitableUnitsCount)
        {
#if UNITY_EDITOR
            if (playersCount >= 32) UnityEngine.Debug.LogError("players mask limit reached, replace int to long");
#endif

            var atLeastOnePlayerHaveEnoughUnits = false;
            suitableUnitsCount = 0;
            playerSquadsFormationMask = 0;

            for (var i = 0; i < playersCount; i++)
            {
                var playerUnitsCount = unitsCountByPlayerId[i];
                var enoughUnitsCount = playerUnitsCount >= RecruitmentRules[i].MinUnitsPerSquad;
                if (enoughUnitsCount)
                {
                    playerSquadsFormationMask |= (1 << i);
                    atLeastOnePlayerHaveEnoughUnits = true;
                    suitableUnitsCount += playerUnitsCount;
                }
            }
            return atLeastOnePlayerHaveEnoughUnits;
        }

        private readonly void PreparePlayerUnitsData(NativeList<CandidateData> candidates, NativeList<UnitData> playerUnits, PlayerKey playerKey, NativeStash<TriangularPosComponent> triangularPositions)
        {
            playerUnits.Clear();

            for (var i = 0; i < candidates.Length; i++)
            {
                var data = candidates[i];
                if (data.PlayerKey != playerKey)
                    continue;

                var pos = triangularPositions.Get(data.Entity).Value.ToFloat3();

                playerUnits.AddNoResize(new()
                {
                    Entity = data.Entity,
                    OriginalPos = pos,
                    ShiftedPos = pos,
                    AssignmentArrayIndex = data.AssignmentArrayIndex
                });
            }
        }

        // fixed by Google AI
        private readonly void DoMeanShift(NativeList<UnitData> playerUnitsData, float searchRadius)
        {
            int shiftedElementsCount;
            var iterationsCount = 0;
            var unitsCount = playerUnitsData.Length;

            do
            {
                shiftedElementsCount = 0;
                for (var i = 0; i < unitsCount; i++)
                {
                    var data = playerUnitsData[i];
                    var pos = data.ShiftedPos;

                    var weightSum = 0f;
                    var newPos = float3.zero; // 1. Инициализируем нулем (или float2.zero)

                    for (var j = 0; j < unitsCount; j++)
                    {
                        var neighbourData = playerUnitsData[j];
                        var distance = TriangularMath.CalculateTriangularDistance(neighbourData.OriginalPos, pos);

                        // 2. Обязательно отсекаем всё, что вне радиуса (чтобы weight не стал отрицательным)
                        if (distance > searchRadius)
                            continue;

                        // 3. Не пропускаем j == i: своя исходная точка дает вес, защищая от деления на 0 у одиночек
                        var weight = 1f - distance / searchRadius;
                        weightSum += weight;
                        newPos += weight * neighbourData.OriginalPos;
                    }

                    if (weightSum > 0f)
                    {
                        data.ShiftedPos = newPos / weightSum;
                        playerUnitsData[i] = data;

                        if (math.distancesq(pos, data.ShiftedPos) > SHIFT_EPSILON_SQ)
                            shiftedElementsCount++;
                    }
                }

                iterationsCount++; 
            }
            while (shiftedElementsCount > 0 && iterationsCount < 10);
        }


        private readonly int CalculateGroups(NativeList<UnitData> playerUnitsData, int minimumUnitsCount, int maxUnitsCount)
        {
            Span<int> memberIndices = stackalloc int[playerUnitsData.Length];
            var nextGroupIndex = 1;

            for (var i = 0; i < playerUnitsData.Length;i++)
            {
                var dataA = playerUnitsData[i];
                if (dataA.GroupIndex != 0)
                    continue;

                var membersCount = 1;
                var writeIndex = 1;
                memberIndices[0] = i;

                var pos = dataA.ShiftedPos;

                for (var j = 0; j < playerUnitsData.Length; j++)
                {
                    if (i == j)
                        continue;

                    var dataB = playerUnitsData[j];
                    if (math.distancesq(pos, dataB.ShiftedPos) < ANCHOR_EPSILON_SQ)
                    {
                        membersCount++;
                        memberIndices[writeIndex++] = j;
                    }
                }

                if (membersCount >= minimumUnitsCount)
                {
                    membersCount = math.max(membersCount, maxUnitsCount);

                    var groupIndex = nextGroupIndex++;
                    for (var k = 0; k < membersCount; k++)
                    {
                        var index = memberIndices[k];
                        var memberData = playerUnitsData[index];
                        memberData.GroupIndex = groupIndex;
                        playerUnitsData[index] = memberData;
                    }
                }
            }

            return nextGroupIndex - 1;
        }

        private readonly void ChangeAssignmentStatus(NativeList<UnitData> playerUnitsData, NativeArray<UnitSquadAssignmentData> assignmentArray)
        {
            for (var i = 0; i < playerUnitsData.Length; i++)
            {
                var data = playerUnitsData[i];
                if (data.GroupIndex == 0)
                    continue;

                var assignmentData = UnitAssignments[data.AssignmentArrayIndex];
                assignmentData = new(data.Entity, data.GroupIndex);
                assignmentArray[data.AssignmentArrayIndex] = assignmentData;
            }
        }
    }
}