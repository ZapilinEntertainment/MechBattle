using Unity.Collections;
using Unity.Mathematics;

namespace ZE.MechBattle.Navigation
{
    public static class HexDataLogic
    {
        public static void FulfilPeakDataArray(NativeBitArray peakData, int3 hexCenter, int radius)
        {
            var i = 0;
            foreach (var pos in new HexTrianglesEnumerator(hexCenter, radius))
            {
                peakData.Set(i++, pos.IsPeak);
            }
        }
    
    }
}
