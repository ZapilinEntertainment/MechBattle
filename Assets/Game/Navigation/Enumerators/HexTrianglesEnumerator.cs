using System.Collections;
using System.Collections.Generic;
using Unity.Burst;
using Unity.Mathematics;

namespace ZE.MechBattle.Navigation
{
    [BurstCompile]
    public struct HexTrianglesEnumerator : IEnumerator<IntTriangularPos>, IEnumerable<IntTriangularPos>
    {
        public readonly IntTriangularPos Current => _sectorEnumerator.Current;
        private readonly int _radius;
        private readonly int3 _center;

        private int _sectorIndex;
        private SubtrianglesCoordsEnumerator _sectorEnumerator;
        

        public HexTrianglesEnumerator(int3 center, int radius)
        {
            _center = center;
            _radius = radius;

            _sectorIndex = default;
            _sectorEnumerator = default;
            ChangeSector(0);
        }

        public bool MoveNext()
        {
            var canContinue = _sectorEnumerator.MoveNext();
            if (canContinue)
            {
                return true;
            }
            else
            {
                if (_sectorIndex < 5)
                {
                    ChangeSector(_sectorIndex + 1);
                    return _sectorEnumerator.MoveNext();
                }                
            }

            return false;
        }

        private void ChangeSector(int sectorIndex)
        {
            _sectorIndex = sectorIndex;

            var edge = (HexEdge)_sectorIndex;
            var sector = (HexSector)_sectorIndex;
            var innerRingTriangle = _center + edge.ToInnerRingOffsetVector();            
            var pinnacle = sector.GetPinnaclePos(new(innerRingTriangle), _radius);

            _sectorEnumerator = new(pinnacle, _radius);
        }

        object IEnumerator.Current => Current;

        public void Dispose() { }

        public void Reset() => ChangeSector(0);

        public HexTrianglesEnumerator GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;

        IEnumerator<IntTriangularPos> IEnumerable<IntTriangularPos>.GetEnumerator() => this;
    }


}
