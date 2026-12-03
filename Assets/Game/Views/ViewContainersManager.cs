using VContainer;
using ZE.Utils;

namespace ZE.MechBattle.Views
{
    public class ViewContainersManager : RegistrationList<IViewContainer>, IViewContainersManager
    {
        private readonly MonoViewContainersFactory _monoContainersFactory;
        private readonly VirtualViewContainersFactory _virtualContainersFactory;

        [Inject]
        public ViewContainersManager(MonoViewContainersFactory monoContainersFactory, VirtualViewContainersFactory virtualViewContainersFactory)
        {
            _monoContainersFactory = monoContainersFactory;
            _virtualContainersFactory = virtualViewContainersFactory;
        }
       

        public (MonoViewContainer container, int id) GetMonoContainer()
        {
            var container = _monoContainersFactory.Get();

            if (container.transform.childCount != 0)
                UnityEngine.Debug.LogError("non-cleared mono container");

            var id = RegisterElement(container);
            return (container, id);
        }

        public (VirtualViewContainer container, int id) GetVirtualContainer()
        {
            var container = _virtualContainersFactory.Get();
            var id = RegisterElement(container);
            return (container, id);
        }

        public int RegisterOneShotContainer(IViewContainer viewContainer) => RegisterElement(viewContainer);

        bool IViewContainersManager.TryGetContainer(int id, out IViewContainer container)
        {
            if (TryGetElement(id, out var rawContainer))
            {
                container = rawContainer;
                return true;
            }
            container = null;
            return false;
        }

    }
}
