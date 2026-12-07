using System;

namespace ZE.MechBattle
{
    public readonly struct UnitKey : IEquatable<UnitKey>
    {
        public readonly int Id;

        public UnitKey(int id)
        {
            Id = id;
        }

        public readonly int CompareTo(UnitKey other) => Id.CompareTo(other.Id);

        public readonly bool Equals(UnitKey other) => Id == other.Id;
        public readonly override bool Equals(object other) => (other is UnitKey playerKey) && Equals(playerKey);
        public static bool operator ==(UnitKey A, UnitKey B) => A.Equals(B);
        public static bool operator !=(UnitKey A, UnitKey B) => !A.Equals(B);
        public override int GetHashCode() => Id.GetHashCode();
    }
}
