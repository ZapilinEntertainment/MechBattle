using System;
using UnityEngine;
using ZE.Utils;

namespace ZE.MechBattle
{
    public class LineDrawerFactory : MonoViewPoolBase<LineDrawer>
    {
        public LineDrawerFactory(LineDrawer prefab, Transform hostOfPools, string poolName) : base(prefab, hostOfPools, poolName, defaultCapacity: 4, maxCapacity : 128)
        {
        }

        public IDisposable DrawLine(LineDrawProtocol protocol)
        {
            var drawer = Get();
            drawer.Setup(protocol);
            return drawer;
        }
    }
}
