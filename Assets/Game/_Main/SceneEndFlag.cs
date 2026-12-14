using System;

namespace ZE.MechBattle
{
    public class SceneEndFlag : IFlag, IComparable<SceneEndFlag>
    {
        public readonly SceneEndMode Mode;

        public SceneEndFlag(SceneEndMode mode)
        {
            Mode = mode;
        }

        public int CompareTo(SceneEndFlag other) => Mode.CompareTo(other.Mode);
    }
}
