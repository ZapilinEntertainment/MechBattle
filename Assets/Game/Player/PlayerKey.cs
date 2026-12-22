using System;

namespace ZE.MechBattle
{
    [Serializable]
    public struct PlayerKey : IComparable<PlayerKey>, IEquatable<PlayerKey>
    {
        public int Id;

        public PlayerKey(int id)
        {
            Id = id;
        }

        public readonly bool IsValid => Id != INVALID_ID;

        public readonly int CompareTo(PlayerKey other) => Id.CompareTo(other.Id);

        public readonly bool Equals(PlayerKey other) => Id == other.Id;
        public readonly override bool Equals(object other) => (other is PlayerKey playerKey) && Equals(playerKey);
        public static bool operator ==(PlayerKey A, PlayerKey B) => A.Equals(B);
        public static bool operator !=(PlayerKey A, PlayerKey B) => !A.Equals(B);
        public override readonly int GetHashCode() => Id.GetHashCode();

        public static readonly PlayerKey Invalid = new(INVALID_ID);

        private const int INVALID_ID = -1;
    }
}
