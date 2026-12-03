using static ZE.MechBattle.CollidersPool;

namespace ZE.MechBattle
{
    public interface ICollidersManager
    {
        (int registrationKey, IPoolingCollider collider) Get(ColliderSetupInfo setupInfo);
        void ReleaseById(int registrationKey);
        bool TryGetCollider(int id, out IPoolingCollider collider);
    }
}
