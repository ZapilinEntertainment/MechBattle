using System;
using UnityEngine;

namespace ZE.MechBattle.Weapons
{
    [Serializable]
    public class WeaponChargeFeatureConfig : IWeaponFeatureConfig
    {
        [field: SerializeField] public WeaponChargeSettings ChargeSettings { get; private set; }
    }
}
