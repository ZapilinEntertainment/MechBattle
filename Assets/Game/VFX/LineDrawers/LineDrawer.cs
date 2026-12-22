using UnityEngine;
using ZE.Utils;

namespace ZE.MechBattle
{
    public class LineDrawer : MonoBehaviour, IPoolableObject<LineDrawer>
    {
        [SerializeField] private RibbonLineRenderer _lineRenderer;
        private IPoolElementReleaser<LineDrawer> _releaser;
        public const string ASSET_PATH = "line_drawer";

        

        public void Setup(LineDrawProtocol protocol)
        {
            _lineRenderer.UpdateDrawData(protocol);
            _lineRenderer.SetVisibility(true);
        }

        public void OnRelease()
        {
            if (_lineRenderer != null)
                _lineRenderer.SetVisibility(false);
        }

        public void AssignReleaser(IPoolElementReleaser<LineDrawer> releaser) => _releaser = releaser;
        public void Dispose() => _releaser?.Release(this);

        public void OnGet() { _lineRenderer.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); }
    }
}
