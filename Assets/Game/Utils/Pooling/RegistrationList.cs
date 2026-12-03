using System;
using System.Collections.Generic;

namespace ZE.Utils
{
    public class RegistrationList<T> where T : IDisposable
    {
        private readonly Dictionary<int, T> _activeContainers = new();
        private int _nextId = 1;

        public bool TryGetElement(int id, out T container) => _activeContainers.TryGetValue(id, out container);

        public void ReleaseById(int id)
        {
            if (!_activeContainers.TryGetValue(id, out var element))
                return;

            _activeContainers.Remove(id);
            // note: if container is poolable, it will return to pool by itself
            element.Dispose();
        }

        public int RegisterElement(T viewContainer)
        {
            var id = _nextId++;
            _activeContainers.Add(id, viewContainer);
            return id;
        }
    }
}
