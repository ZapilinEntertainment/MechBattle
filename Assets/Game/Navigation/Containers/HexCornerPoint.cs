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

    public readonly struct HexCornerPoint
    {
        public readonly int2 HexCoord;
        public readonly HexCorner Corner;

        public HexCornerPoint(int2 hexCoord, HexCorner corner)
        {
            HexCoord = hexCoord;
            Corner = corner;
        }
    }
}
