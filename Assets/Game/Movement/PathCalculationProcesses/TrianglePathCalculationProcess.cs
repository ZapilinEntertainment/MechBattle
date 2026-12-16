using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle
{
    public class TrianglePathCalculationProcess : PathCalculationProcess<IntTriangularPos, IntTriangularPos>
    {
        private readonly INavigationMap _map;
        private readonly TriangularPathJobCollections _collections;
        private ConstructTriangularPathJob _job;

        public TrianglePathCalculationProcess(Allocator allocator, INavigationMap map)
        {
            _map = map;
            _collections = new(allocator, new(int2.zero, map), map.Settings);
            _job = new()
            {
                CalculationData = _collections.CalculationData,
                OpenedList = _collections.OpenedList,
                PassabilityData = _collections.PassabilityData,
                ResultList = _collections.ResultList,
                PathCost = _collections.PathCostReference
            };
        }

        protected override JobHandle LaunchJob(PathInput<IntTriangularPos> input)
        {
            ChangeTrianglePathJobSetupDataCommand.Execute(ref _job, _collections, input.Start, _map);
            _job.Start = input.Start;
            _job.End = input.End;
            return _job.ScheduleByRef();
        }

        protected override PathCalculationResult<IntTriangularPos, IntTriangularPos> FormResults()
        {
            // todo: rework to storing directions only, instead of IntTriangular pos (byte vs 3 x int)

            var rawResultsData = _collections.ResultList;
            var resultsLength = rawResultsData.Length;
            var lastNode = resultsLength == 0 ? default : rawResultsData[resultsLength - 1];
            var hasReachedTarget = lastNode == _job.End;
            return new PathCalculationResult<IntTriangularPos, IntTriangularPos>(
                start: _job.Start,
                end: _job.End,
                readOnlyPoints: rawResultsData.AsArray().AsReadOnly(), 
                pathCost: _collections.PathCostReference.Value, 
                hasReachedTarget: hasReachedTarget);
        }

        protected override void DisposeResources()
        {
            _job = default;
            _collections.Dispose();
        }
    }
}
