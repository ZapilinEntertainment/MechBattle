using ZE.MechBattle.Ecs;

namespace ZE.MechBattle.FactionControls
{
    public readonly struct SquadRecruitmentRules
    {
        public readonly FreeUnitsActionsFlag ActionsFlags;
        public readonly int CandidatesSearchTriangularRadius;
        public readonly int MaxUnitsPerSquad;
        public readonly int MinUnitsPerSquad;

        public SquadRecruitmentRules(FreeUnitsActionsFlag actionsFlag, int candidateSearchTriangularRadius, int minUnitsPerSquad, int maxUnitsPerSquad)
        {
            ActionsFlags = actionsFlag;
            CandidatesSearchTriangularRadius = candidateSearchTriangularRadius;
            MaxUnitsPerSquad = maxUnitsPerSquad;
            MinUnitsPerSquad = minUnitsPerSquad;
        }

        public SquadRecruitmentRules(FreeUnitsStrategyComponent component)
        {

            ActionsFlags = component.Flags;
            CandidatesSearchTriangularRadius = component.TriangleRadius;
            MaxUnitsPerSquad = component.MaxUnitsInSquad;
            MinUnitsPerSquad = component.MinUnitsInSquad;
        }
    }
}
