using Scellecs.Morpeh;
using System.Collections.Generic;
using ZE.MechBattle.Ecs;

namespace ZE.MechBattle
{
    // optimized by Google AI (12 k units: 2.6 ms -> 0.45 ms)
    public static class SyncHierarchyComponentsCommand
    {
        // Используем Stack или List для запоминания пути до родителя без аллокаций
        private static readonly List<Entity> _pathBuffer = new(16);

        public static bool Execute<T>(Filter filter, Stash<ParentEntityComponent> parentsStash, Stash<T> componentStash, T syncValue)
            where T : struct, IComponent
        {
            var dirtyFlag = false;

            foreach (var entity in filter)
            {
                // Если компонент уже есть (например, добавлен на предыдущей итерации), пропускаем
                if (componentStash.Has(entity))
                    continue;

                _pathBuffer.Clear();
                var current = entity;
                var shouldSync = false;

                // Поднимаемся вверх по иерархии
                while (parentsStash.Has(current))
                {
                    var parent = parentsStash.Get(current).Value;
                    if (componentStash.Has(parent))
                    {
                        shouldSync = true;
                        break;
                    }

                    _pathBuffer.Add(current);
                    current = parent;
                }

                // Если нашли родителя с компонентом, проставляем значение всей цепочке потомков
                if (shouldSync)
                {
                    componentStash.Set(entity, syncValue);
                    for (int i = 0; i < _pathBuffer.Count; i++)
                    {
                        componentStash.Set(_pathBuffer[i], syncValue);
                    }
                    dirtyFlag = true;
                }
            }

            _pathBuffer.Clear();
            return dirtyFlag;
        }
    }
}
