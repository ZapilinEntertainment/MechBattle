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
        public IReadOnlyList<HexCornerPoint> Corners => _points;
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
            var list = new List<HexCornerPoint>(32) { startEdgeKey.Start}; 
            // start edge will be added at the end

            do
            {
                // note: we add both start and end key of each edge, despite some of them are equal hex intersection points
                // because of importance of which hex side they are into
                // (there can be borders on both side of the edge, sow we will draw them with offset)

                bool TryAddEdge(HexEdgeKey key)
                {
                    if (outerEdges.TryGetValue(key, out var neighbourDrawKey) && neighbourDrawKey == startDrawKey)
                    {
                        if (list.Count != 0 && list[list.Count-1] != key.Start) 
                            list.Add(key.Start);
                        list.Add(key.End);

                        currentEdgeKey = key;
                        handledCorners.Add(key);
                        return true;
                    }

                    return false;
                }

                var nextEdgeNeighbourHexKey = new HexEdgeKey(currentEdgeKey.HexCoord + currentEdgeKey.Edge.Next().ToHexOffsetVector(), currentEdgeKey.Edge.Previous());
                if (TryAddEdge(nextEdgeNeighbourHexKey))
                    continue;

                var sameHexNextEdgeKey = new HexEdgeKey(currentEdgeKey.HexCoord, currentEdgeKey.Edge.Next());
                if (TryAddEdge(sameHexNextEdgeKey))
                    continue;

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
