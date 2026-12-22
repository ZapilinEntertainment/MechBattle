using System;
using Unity.Mathematics;
using Unity.Burst;
using Unity.Collections;
using System.Runtime.CompilerServices;
using TriInspector;

namespace ZE.MechBattle.Navigation
{
    [Serializable]
    public struct HexEdgeKey : IEquatable<HexEdgeKey>
    {
        [ShowInInspector] private string SerializedOutput => ToString();

        public readonly int2 HexCoord => _value.xy;
        public readonly HexEdge Edge => (HexEdge)_value.z;
        public readonly int EdgeIndex => _value.z;
        
        public readonly float2 EdgeCenterHexCoord => _value.xy + Edge.ToEdgePosOffsetVector();
        public readonly HexCornerPoint Start => new(HexCoord, Edge.GetStartCorner());
        public readonly HexCornerPoint End => new(HexCoord, Edge.GetEndCorner());

        private readonly int3 _value;

        public HexEdgeKey(int hexCoordX, int hexCoordY, HexEdge edge)
        {
            _value = new int3(hexCoordX, hexCoordY, (int)edge);
        }

        public HexEdgeKey(int2 hexPos, HexEdge edge)
        {
            _value = new int3(hexPos, (int)edge);
        }

        public HexEdgeKey(int2 hexPos, int edge)
        {
            _value = new int3(hexPos, edge);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(HexEdgeKey other) => math.all(_value == other._value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode() => (int)math.hash(_value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int2 ToNextHexCoord() => _value.xy + Edge.ToHexOffsetVector();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public HexEdgeKey ToOpposite() => new(ToNextHexCoord(), Edge.ToOpposite());


        public static bool operator ==(HexEdgeKey left, HexEdgeKey right) => left.Equals(right);
        public static bool operator !=(HexEdgeKey left, HexEdgeKey right) => !left.Equals(right);
        public override bool Equals(object obj) => obj is HexEdgeKey other && Equals(other);
        public override string ToString() => $"{HexCoord}:{Edge}";
    }
}
