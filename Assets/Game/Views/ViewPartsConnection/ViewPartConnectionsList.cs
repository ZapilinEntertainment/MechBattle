using Scellecs.Morpeh;
using System.Collections.Generic;

namespace ZE.MechBattle
{
    public class ViewPartConnectionsList
    {
        private readonly Dictionary<IViewConnectionsPoint, List<IConnectableViewPart>> _pointConnections = new(16);
        private readonly Dictionary<int, IConnectableViewPart> _registrationConnections = new();
        private int _nextId = 1;


        public void RegisterConnection(IViewConnectionsPoint point, IConnectableViewPart part)
        {
            if (!_pointConnections.TryGetValue(point, out var pointConnectionsList))
            {
                pointConnectionsList = new();
                _pointConnections.Add(point, pointConnectionsList);
            }
            pointConnectionsList.Add(part);
        }

        public int RegisterConnection(IConnectableViewPart connectable)
        {
            var id = _nextId++;
            _registrationConnections.Add(id, connectable);
            return id;
        }

        public void DisconnectAllAndRemove(IViewConnectionsPoint point)
        {
            if (!_pointConnections.TryGetValue(point, out var pointConnectionsList))
                return;

            foreach (var connectedPart in pointConnectionsList)
            {
                connectedPart.OnDisconnected();
            }
            _pointConnections.Remove(point);
        }

        public void DisconnectAndRemove(int registrationKey)
        {
            if (!_registrationConnections.TryGetValue(registrationKey, out var connectable))
                return;

            connectable.OnDisconnected();
            _registrationConnections.Remove(registrationKey);
        }
    
    }
}
