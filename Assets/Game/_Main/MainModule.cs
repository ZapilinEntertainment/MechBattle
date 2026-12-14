using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    public class MainModule : EcsFeatureModule<MainSystemsInstaller>
    {
        protected override MainSystemsInstaller CreateQueue() => new();
    }
}
