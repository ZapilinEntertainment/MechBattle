namespace ZE.MechBattle
{
    public static class GameConstants
    {
        public const float AIM_RAY_LENGTH = 1000f;
        public const float SQRT_OF_THREE = 1.73205f;

        public const int MAX_VIEW_INSTANTIATIONS_PER_FRAME = 16;
        public const int MAX_MONO_VIEWS_COUNT = 16000;
        public const int MAX_EXPLOSIONS_PER_FRAME = 64;

        public static readonly PlayerKey LOCAL_PLAYER_KEY = new(1);

        public const int SQUAD_GUARD_RADIUS = 1; // in hexes

        public const float SPHERE_COLLIDER_DISABLE_DISTANCE_CF = 250f;
        public const float BOX_COLLIDER_DISABLE_DISTANCE_CF = 0.806f * SPHERE_COLLIDER_DISABLE_DISTANCE_CF;
        public const float MAX_COLLIDER_DISABLE_DISTANCE = 5000f;
    }
}
