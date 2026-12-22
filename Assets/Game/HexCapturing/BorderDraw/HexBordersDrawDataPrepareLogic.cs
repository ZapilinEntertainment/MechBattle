using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using ZE.MechBattle.Navigation;

namespace ZE.MechBattle.HexCapturing
{
    public class HexBordersDrawDataPrepareLogic
    {
        private const float BORDER_WIDTH = 5f;
        private static readonly Vector3 HEIGHT_OFFSET = new(0f, 0.1f, 0f);
        private static readonly Quaternion ROTATE_LEFT = Quaternion.Euler(0f, -30f, 0f);
        private static readonly Quaternion ROTATE_RIGHT = Quaternion.Euler(0f, 30f, 0f);

        private readonly struct CornersData
        {
            private readonly HexVerticesPreset _verticesPreset;
            private readonly float _hexEdgeLength;

            public CornersData (float hexEdgeLength)
            {
                _hexEdgeLength = hexEdgeLength;
                _verticesPreset = new(_hexEdgeLength - BORDER_WIDTH);
            }

            public Vector3 GetCornerPosition(HexCornerPoint point)
            {
                var offset = _verticesPreset[point.Corner];
                var center = HexMath.HexToWorld(point.HexCoord, _hexEdgeLength);
                return new Vector3(center.x + offset.x, 0f, center.y + offset.y);
            }


        }

        public static LineDrawProtocol GetBorderDrawProtocol(IReadOnlyList<HexCornerPoint> corners, Material material, float hexEdgeLength)
        {
            var points = new LinePoint[corners.Count];

            var i = 0;
            Vector3 posB;
            Quaternion lookRotation;
            var cornersData = new CornersData(hexEdgeLength);

            do
            {
                var cornerA = corners[i];
                var cornerB = corners[i + 1];

                var posA = cornersData.GetCornerPosition(cornerA);
                posB = cornersData.GetCornerPosition(cornerB);
#if UNITY_EDITOR
                if (posA == posB)
                    UnityEngine.Debug.LogError(i);
#endif

                var hexTransition = i != 0 && math.any(corners[i - 1].HexCoord != cornerA.HexCoord);                
                var dir = (posB - posA).normalized;
                lookRotation = Quaternion.LookRotation(dir, Vector3.up) ;

                if (hexTransition)
                {
                    points[i] = new LinePoint() 
                    { 
                        Position = posA + HEIGHT_OFFSET, 
                        Rotation = lookRotation, 
                        Width = BORDER_WIDTH 
                    };
                }
                else
                {
                    var correctionRotation = math.all(cornerA.HexCoord == cornerB.HexCoord) ? ROTATE_LEFT : ROTATE_RIGHT;
                    points[i] = new LinePoint() 
                    { 
                        Position = posA + HEIGHT_OFFSET, 
                        Rotation = lookRotation * correctionRotation,
                        Width = BORDER_WIDTH 
                    };
                }
                
                i++;
            }
            while (i < corners.Count - 1);

            points[i] = new LinePoint() { Position = posB, Rotation = lookRotation * ROTATE_RIGHT, Width = BORDER_WIDTH };

            return new()
            {
                Points = points,
                Material = material,
                TextureScale = new Vector2(0.1f, 1f),
            };
        }

        
    }
}
