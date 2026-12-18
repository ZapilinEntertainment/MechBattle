using System;
using Unity.Mathematics;

namespace ZE.MechBattle.HexCapturing
{
    public readonly struct HexDataKey : IEquatable<HexDataKey>
    {
        public readonly PlayerKey PlayerKey;
        public readonly int2 HexCoord;

        public HexDataKey(int2 hexCoord, PlayerKey player)
        {
            PlayerKey = player;
            HexCoord = hexCoord;
        }

        public bool Equals(HexDataKey other)
        {
            return PlayerKey == other.PlayerKey && HexCoord.Equals(other.HexCoord);
        }

        public override bool Equals(object obj)
        {
            return obj is HexDataKey other && Equals(other);
        }

        public override int GetHashCode() => HashCode.Combine(PlayerKey, HexCoord);
    }
}
