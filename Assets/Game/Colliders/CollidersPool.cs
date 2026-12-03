using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Pool;
using VContainer;
using ZE.Utils;

namespace ZE.MechBattle
{
    public class CollidersPool : DisposableGameObject, ICollidersManager
    {
        public interface IPoolingCollider : IConnectableViewPart, ISingleColliderView, IPoolableObject, IMonoView
        {
            void SetupColliderInfo(ColliderSetupInfo info);
            void SwitchActivity(bool isActive);
        }

        private class SpherePoolingCollider : PoolingCollider<SphereCollider>
        {
            private IPoolElementReleaser<SpherePoolingCollider> _releaser;

            public SpherePoolingCollider(SphereCollider collider, IPoolElementReleaser<SpherePoolingCollider> releaser) : base(collider) 
            {
                _releaser = releaser;
            }

            public override void SetupColliderInfo(ColliderSetupInfo info)
            {
                _collider.radius = math.max( math.max(info.Size.x, info.Size.y), info.Size.z);
            }

            protected override void Release() => _releaser.Release(this);
        }

        private class BoxPoolingCollider : PoolingCollider<BoxCollider>
        {
            private readonly IPoolElementReleaser<BoxPoolingCollider> _releaser;
            public BoxPoolingCollider(BoxCollider collider, IPoolElementReleaser<BoxPoolingCollider> releaser) : base(collider) 
            {
                _releaser = releaser;
            }

            public override void SetupColliderInfo(ColliderSetupInfo info)
            {
                _collider.size = info.Size;
            }

            protected override void Release() => _releaser.Release(this);
        }

        private abstract class PoolingCollider<T> : IPoolingCollider, IPoolableObject<PoolingCollider<T>> where T : Collider
        {
            protected readonly T _collider;

            private readonly Transform _transform;
            private readonly int _colliderInstanceId;

            public int ColliderInstanceId => _colliderInstanceId;

            public Transform Transform => _transform;
            public GameObject GameObject => _transform.gameObject;

            public PoolingCollider(T collider)
            {
                _collider = collider;
                _transform = _collider.transform;
                _colliderInstanceId = _collider.GetInstanceID();
                _collider.enabled = false;
            }

            public abstract void SetupColliderInfo(ColliderSetupInfo info);

            public void OnDisconnected() => Release();

            public void AssignReleaser(IPoolElementReleaser<PoolingCollider<T>> releaser) { }

            // disabled by default
            public void OnGet() { }

            public void OnRelease() => _collider.enabled = false;

            public void Dispose() => Release();

            protected abstract void Release();

            public void SetParent(Transform parent) => _transform.parent = parent;

            public void SwitchActivity(bool isActive) => _collider.enabled = isActive;
        }


        private ObjectPool<BoxPoolingCollider> _boxCollidersPool;
        private ObjectPool<SpherePoolingCollider> _sphereCollidersPool;
        private Transform _poolHost;
        private PoolElementReleaser<BoxPoolingCollider> _boxReleaser;
        private PoolElementReleaser<SpherePoolingCollider> _sphereReleaser;

        private readonly RegistrationList<IPoolingCollider> _registrationList = new();

        public void Awake()
        {
            GameObject.DontDestroyOnLoad(gameObject);

            _poolHost = transform;

            _boxCollidersPool = new ObjectPool<BoxPoolingCollider>(
                createFunc: CreateBoxCollider,
                actionOnGet: OnColliderGet,
                actionOnRelease: OnColliderRelease,
                defaultCapacity: 0);

            _sphereCollidersPool = new ObjectPool<SpherePoolingCollider>(
                createFunc: CreateSphereCollider,
                actionOnGet: OnColliderGet,
                actionOnRelease: OnColliderRelease,
                defaultCapacity: 0);


            _boxReleaser = new(_boxCollidersPool);
            _sphereReleaser = new(_sphereCollidersPool);
        }

        private BoxPoolingCollider CreateBoxCollider() => new(i_CreateColliderHost<BoxCollider>(), _boxReleaser);
        private SpherePoolingCollider CreateSphereCollider() => new(i_CreateColliderHost<SphereCollider>(), _sphereReleaser);



        private T i_CreateColliderHost<T>() where T : Collider
        {
            var go = new GameObject();
            go.transform.parent = _poolHost;
            return go.AddComponent<T>();
        }

        private void OnColliderGet(IPoolingCollider collider) => collider.OnGet();

        private void OnColliderRelease(IPoolingCollider collider)
        {
            collider.OnRelease();
            collider.SetParent(_poolHost);
        }

        protected override void OnDisposed()
        {
            _boxCollidersPool.Dispose();
            _sphereCollidersPool.Dispose();
            base.OnDisposed();           
        }

      

        #region ICollidersManager
        public (int registrationKey, IPoolingCollider collider) Get(ColliderSetupInfo setupInfo)
        {
            IPoolingCollider collider = setupInfo.ColliderType == ColliderType.Box ? _boxCollidersPool.Get() : _sphereCollidersPool.Get();
            collider.SetupColliderInfo(setupInfo);
            var id = _registrationList.RegisterElement(collider);
            return (id, collider);
        }

        public void ReleaseById(int registrationKey)
        {
            _registrationList.ReleaseById(registrationKey);
        }

        public bool TryGetCollider(int id, out IPoolingCollider collider) => _registrationList.TryGetElement(id, out collider);
        #endregion
    }
}
