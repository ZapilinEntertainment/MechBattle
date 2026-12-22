using UnityEngine;
using VContainer;
using TriInspector;
using ZE.MechBattle.Navigation;
using R3;
using ZE.MechBattle.HexCapturing;
using System;

namespace ZE.MechBattle.Develop
{
    public class BorderDrawerTestUtility : MonoBehaviour
    {
        [SerializeField] private HexCornerPoint[] _points;
        [SerializeField] private Material _material;
        [SerializeField] private float _hexEdgeLength = 100f;

        private IDisposable _disposable;
        private LineDrawerFactory _factory;
       


        [Inject]
        public void Inject(LineDrawerFactory lineDrawerFactory)
        {
            _factory = lineDrawerFactory;
        }

        [Button("Redraw"), ShowInPlayMode]
        private void Redraw()
        {
            if (_disposable != null)
            {
                _disposable.Dispose();
                _disposable = null;
            }
            

            if (_points.Length == 0)
                return;

            var drawProtocol = HexBordersDrawDataPrepareLogic.GetBorderDrawProtocol(_points, _material, _hexEdgeLength);
            _disposable = _factory.DrawLine(drawProtocol);
        }
    }
}
