using System;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    [Serializable]
    public class MainModule : EcsFeatureModule<MainSystemsInstaller>
    {
        protected override MainSystemsInstaller CreateQueue() => new();
    }
}
