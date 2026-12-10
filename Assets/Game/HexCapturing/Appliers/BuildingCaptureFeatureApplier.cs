using Scellecs.Morpeh;
using VContainer;

namespace ZE.MechBattle
{
    internal class BuildingCaptureFeatureApplier : BuildingFeatureApplierBase<BuildingCaptureFeatureComponent>
    {
        public override BuildingFunctionFlags RequiredFlagsMask => BuildingFunctionFlags.CaptureResist;
        private readonly CaptureFeatureApplier _applyHandler;
        
 
        [Inject]
        public BuildingCaptureFeatureApplier(CaptureFeatureApplier applyHandler)
        {
            _applyHandler = applyHandler;
        }

        protected override void ApplyBuildingFeature(Entity buildingEntity, BuildingCaptureFeatureComponent captureComponent)
        {
            _applyHandler.Apply(buildingEntity, captureComponent.CaptureBehaviour);
        }
    }
}
