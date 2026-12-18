using System;
using System.Collections.Generic;
using Unity.Mathematics;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle.HexCapturing
{
    public readonly struct HexBorderData
    {
        public readonly HexBorderDrawKey Key;
        public readonly int Iteration;

        public HexBorderData(HexBorderDrawKey key, int iteration)
        {
            Key = key;
            Iteration = iteration;
        }
    }

    public readonly struct CapturedZoneBordersData
    {
        public readonly HexBorderDrawKey DrawKey;
        public IReadOnlyList<HexCornerPoint> Points => _points;
        private readonly List<HexCornerPoint> _points;

        public CapturedZoneBordersData(HexBorderDrawKey drawKey, List<HexCornerPoint> cornerPoints)
        {
            DrawKey = drawKey;
            _points = cornerPoints;
        }
    }

    public static class BorderLineConstructionLogic
    {
        public static List<CapturedZoneBordersData> Execute(IReadOnlyDictionary<int2, HexBorderData> borderData)
        {
            var outerEdges = new Dictionary<HexEdgeKey, HexBorderDrawKey>(capacity: borderData.Count);

            Span<int2> edgeOffset = stackalloc int2[6];
            for (var i = 0; i < 6; i++)
            {
                edgeOffset[i] = ((HexEdge)i).ToHexOffsetVector();
            }


            foreach (var border in borderData)
            {
                var hexCoord = border.Key;
                var borderDrawKey = border.Value.Key;

                for (var i = 0; i < 6; i++)
                {
                    var neighbourHexCoord = hexCoord + edgeOffset[i];
                    if (!borderData.TryGetValue(neighbourHexCoord, out var neighbourData) || neighbourData.Key != borderDrawKey)
                    {
                        var edgeKey = new HexEdgeKey(hexCoord, i);
                        outerEdges.Add(edgeKey, borderDrawKey);
                    }
                }
            }

            // combine in groups of CapturedZoneBordersData
            var handledCorners = new HashSet<HexEdgeKey>(outerEdges.Count);
            var borderZones = new List<CapturedZoneBordersData>(4);
            foreach (var kvp in outerEdges)
            {
                var key = kvp.Key;
                if (handledCorners.Contains(key))
                    continue;

                var corners = FormBorderPointsList(key, kvp.Value, outerEdges, handledCorners);
                borderZones.Add(new(kvp.Value, corners));
            }
            return borderZones;
        }

        private static List<HexCornerPoint> FormBorderPointsList(
            HexEdgeKey startEdgeKey,
            HexBorderDrawKey startDrawKey,
            IReadOnlyDictionary<HexEdgeKey, HexBorderDrawKey> outerEdges, 
            HashSet<HexEdgeKey> handledCorners)
        {
            HexEdgeKey currentEdgeKey = startEdgeKey;
            var list = new List<HexCornerPoint>(32)
            {
                currentEdgeKey.Start,
                currentEdgeKey.End
            };

            do
            {
                // note: we add both start and end key of each edge, despite some of them are equal hex intersection points
                // because of importance of which hex side they are into
                // (there can be borders on both side of the edge, sow we will draw them with offset)

                var nextEdgeKey = new HexEdgeKey(startEdgeKey.HexCoord + startEdgeKey.Edge.Next().ToHexOffsetVector(), startEdgeKey.Edge.Previous());
                if (outerEdges.TryGetValue(nextEdgeKey, out var neighbourDrawKey) && neighbourDrawKey == startDrawKey)
                {
                    list.Add(nextEdgeKey.Start);
                    list.Add(nextEdgeKey.End);

                    currentEdgeKey = nextEdgeKey;
                    handledCorners.Add(nextEdgeKey);
                    continue;
                }

                nextEdgeKey = new HexEdgeKey(startEdgeKey.HexCoord, startEdgeKey.Edge.Next());
                if (outerEdges.TryGetValue(nextEdgeKey, out var sameHexDrawKey) && sameHexDrawKey == startDrawKey)
                {
                    list.Add(nextEdgeKey.Start);
                    list.Add( nextEdgeKey.End);

                    currentEdgeKey = nextEdgeKey;
                    handledCorners.Add(nextEdgeKey);
                    continue;
                }

#if UNITY_EDITOR
                UnityEngine.Debug.LogError("cannot complete the border line");
#endif
                break;
            }
            while (currentEdgeKey != startEdgeKey);

            return list;
        }

    }
}
