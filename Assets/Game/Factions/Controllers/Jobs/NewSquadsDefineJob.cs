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
        private const int FORM_SQUAD_FLAG = (int)FreeUnitsActionsFlag.FormNewSquads;

        private struct CandidateData
        {
            public Entity Entity;
            public PlayerKey PlayerKey;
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
            if (!CheckIfUnitsEnoughForSquadFormation(playersCount, unitsCountByPlayerId, out var playerSquadFormationPossibilityMask, out var maxPlayerUnits))
                return;
            // 2. iterate over each player's units
            var playerUnitsData = new NativeList<GroupUnitData>(maxPlayerUnits, Allocator.Temp);
            var nextGroupIndex = 1;
            for (var playerId = 0; playerId < playersCount; playerId++)
            {
                if ((playerSquadFormationPossibilityMask & (1 << playerId)) == 0)
                    continue;

                var recruitmentRules = RecruitmentRules[playerId];
                if (!recruitmentRules.IsValid || (recruitmentRules.ActionsFlags & FORM_SQUAD_FLAG) != FORM_SQUAD_FLAG)
                    continue;

                PreparePlayerUnitsData(candidatesList, playerUnitsData, new(playerId), TriangularPositions);

                var searchRadius = (float)recruitmentRules.CandidatesSearchTriangularRadius;
                DoMeanShift(playerUnitsData, searchRadius);

                var groupsCount =
                    CalculateGroupsLogic.Execute(
                        playerUnitsData,
                        recruitmentRules.CandidatesSearchTriangularRadius,
                        recruitmentRules.MinUnitsPerSquad,
                        recruitmentRules.MaxUnitsPerSquad,
                        ref nextGroupIndex,
                        ANCHOR_EPSILON_SQ);
                //UnityEngine.Debug.Log($"groups count:{groupsCount}");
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

        private readonly bool CheckIfUnitsEnoughForSquadFormation(int playersCount, Span<int> unitsCountByPlayerId, out int playerSquadsFormationMask, out int maxPlayerUnits)
        {
#if UNITY_EDITOR
            if (playersCount >= 32) UnityEngine.Debug.LogError("players mask limit reached, replace int to long");
#endif

            var atLeastOnePlayerHaveEnoughUnits = false;
            maxPlayerUnits = 0;
            playerSquadsFormationMask = 0;

            for (var i = 0; i < playersCount; i++)
            {
                var rules = RecruitmentRules[i];
                if (!rules.IsValid)
                    continue;

                var playerUnitsCount = unitsCountByPlayerId[i];
                
                if (playerUnitsCount >= rules.MinUnitsPerSquad)
                {
                    playerSquadsFormationMask |= (1 << i);
                    atLeastOnePlayerHaveEnoughUnits = true;
                    maxPlayerUnits = math.max(maxPlayerUnits, playerUnitsCount);                    
                }
            }
            return atLeastOnePlayerHaveEnoughUnits;
        }

        private static void PreparePlayerUnitsData(NativeList<CandidateData> candidates, NativeList<GroupUnitData> playerUnits, PlayerKey playerKey, NativeStash<TriangularPosComponent> triangularPositions)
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
        private static void DoMeanShift(NativeList<GroupUnitData> playerUnitsData, float searchRadius)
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

        private static void ChangeAssignmentStatus(NativeList<GroupUnitData> playerUnitsData, NativeArray<UnitSquadAssignmentData> assignmentArray)
        {
            for (var i = 0; i < playerUnitsData.Length; i++)
            {
                var data = playerUnitsData[i];
                if (data.GroupIndex == 0)
                    continue;

                assignmentArray[data.AssignmentArrayIndex] = new UnitSquadAssignmentData(data.Entity, data.GroupIndex);
            }
        }
    }
}