using System;


namespace ZE.MechBattle.HexCapturing
{
    public enum HexBorderDrawMode : byte
    {
        Capturing = 0,
        Captured = 1,
        Conflict = 2
    }

    public readonly struct HexBorderDrawKey : IEquatable<HexBorderDrawKey>
    {
        public readonly PlayerKey PlayerKey;
        public readonly HexBorderDrawMode BorderType;

        public HexBorderDrawKey(PlayerKey playerKey, HexBorderDrawMode borderType)
        {
            PlayerKey = playerKey;
            BorderType = borderType;
        }

        public bool Equals(HexBorderDrawKey other) => PlayerKey == other.PlayerKey && BorderType == other.BorderType;
        public override bool Equals(object obj) => obj is HexBorderDrawKey other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(PlayerKey, (int)BorderType);

        public static bool operator ==(HexBorderDrawKey A, HexBorderDrawKey B) => A.Equals(B);
        public static bool operator !=(HexBorderDrawKey A, HexBorderDrawKey B) => !A.Equals(B);
    }

}
