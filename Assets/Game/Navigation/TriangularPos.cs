using System;
using System.Runtime.CompilerServices;
using TriInspector;
using Unity.Burst;
using Unity.Mathematics;

namespace ZE.MechBattle.Navigation
{
    // contains only existing standartized triangles coords
    public readonly struct IntTriangularPos : IEquatable<IntTriangularPos>
    {
        public const int SERIALIZATION_LENGTH = sizeof(int) * 3;

        public readonly int DownLeft;
        public readonly int Up;
        public readonly int DownRight;

        [ShowInInspector, ReadOnly] public int X => DownLeft;
        [ShowInInspector, ReadOnly] public int Y => Up;
        [ShowInInspector, ReadOnly] public int Z => DownRight;

        public int2 XZ => new(X,Z);
        public int2 XY => new(X,Y);
        public int2 YZ => new(Y,Z);

        public bool IsPeak => (DownLeft + Up + DownRight) % 3 != 1;

        // Позиция + Вектор смещения = Новая каноническая позиция (сумма -1 или +1)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IntTriangularPos operator +(IntTriangularPos a, int3 delta) =>
            new IntTriangularPos(a.DownLeft + delta.x, a.Up + delta.y, a.DownRight + delta.z);

        // Позиция - Позиция = Стандартизированный вектор смещения (int3)
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int3 operator -(IntTriangularPos a, IntTriangularPos b) =>
            TriangularMath.StandartizeTriangularDirection(new int3(a.DownLeft - b.DownLeft, a.Up - b.Up, a.DownRight - b.DownRight));


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator int3(IntTriangularPos sourceObject) => sourceObject.ToInt3();

        public override string ToString() => $"({DownLeft},{Up},{DownRight}) {(IsPeak ? "peak" : "valley")}";

        public static bool operator ==(IntTriangularPos a, IntTriangularPos b) => a.Equals(b);

        public static bool operator !=(IntTriangularPos a, IntTriangularPos b) => !(a == b);

        public override bool Equals(object obj) => obj is IntTriangularPos other && Equals(other);

        // corrected by GoogleAI
        public bool Equals(IntTriangularPos other) => DownLeft == other.DownLeft && Up == other.Up && DownRight == other.DownRight;


        // corrected by GoogleAI
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + DownLeft;
                hash = hash * 31 + Up;
                hash = hash * 31 + DownRight;
                return hash;
            }
        }

        public int3 ToInt3() => new(DownLeft, Up, DownRight);
        public float3 ToFloat3() => new(DownLeft, Up, DownRight);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsPointCoordinate() => DownLeft + Up + DownRight == 0;


        // optimized by Google AI
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IntTriangularPos(int downLeft, int up, int downRight)
        {
            int3 v = new int3(downLeft, up, downRight);
            int sum = math.csum(v);

#if UNITY_EDITOR
            if (sum == 0 || math.abs(sum) > 2)
                UnityEngine.Debug.LogError($"Invalid IntTriangularPos sum ({sum}): ({downLeft}, {up}, {downRight})");
#endif

            int offset = math.select(0, sum >> 1, math.abs(sum) == 2);
            v -= offset;

            DownLeft = v.x;
            Up = v.y;
            DownRight = v.z;
        }


        public IntTriangularPos(int3 pos) : this(pos.x, pos.y, pos.z) { }
    }
}
