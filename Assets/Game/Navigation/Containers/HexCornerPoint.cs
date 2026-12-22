using System;
using Unity.Mathematics;

namespace ZE.MechBattle.Navigation
{
    public enum HexCorner : byte
    {
        TopLeft = 0,
        TopRight,
        Right,
        BottomRight,
        BottomLeft,
        Left,       
    }

    [Serializable]
    public struct HexCornerPoint : IEquatable<HexCornerPoint>
    {
        public int2 HexCoord;
        public HexCorner Corner;

        public HexCornerPoint(int2 hexCoord, HexCorner corner)
        {
            HexCoord = hexCoord;
            Corner = corner;
        }

        public bool Equals(HexCornerPoint other) => math.all(HexCoord == other.HexCoord) && Corner == other.Corner;
        public static bool operator== (HexCornerPoint A, HexCornerPoint B) => A.Equals(B);
        public static bool operator !=(HexCornerPoint A, HexCornerPoint B) => !A.Equals(B);

        public override int GetHashCode() => HashCode.Combine(HexCoord, Corner);
        public override bool Equals(Object o) => o is HexCornerPoint hexCornerPoint && hexCornerPoint.Equals(this);
    }
}
