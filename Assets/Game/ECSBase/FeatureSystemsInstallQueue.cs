using System;
using System.Collections.Generic;
using Scellecs.Morpeh;
using VContainer;

namespace ZE.MechBattle.Ecs
{
    // improved by Google AI
    public abstract class FeatureSystemsInstallQueue : IFeatureInstaller
    {
        public const int FACTORY_KEY = 1;

        public interface ISystemsOperator
        {
            ISystemRegistration<TSystem> AddSystem<TSystem>(SystemGroupOrder order)
                where TSystem : class, ISystem;
        }

        public interface ISystemRegistration<TSystem>
            where TSystem : class, ISystem
        {
            ISystemRegistration<TSystem> WithJobScheduling();
            void SetInterfaceBinder(Action<IContainerBuilder> binder);
        }

        private interface IRegistrationEntry
        {
            void Bind(IContainerBuilder builder);
            void Init(MorpehSystemInstallHandler handler);
        }

        private sealed class SystemRegistration<TSystem> : ISystemRegistration<TSystem>, IRegistrationEntry
            where TSystem : class, ISystem
        {
            private readonly SystemGroupOrder _order;
            private Action<IContainerBuilder> _interfaceBinder;
            private bool _isJobScheduled;

            public SystemRegistration(SystemGroupOrder order)
            {
                _order = order;
            }

            public ISystemRegistration<TSystem> WithJobScheduling()
            {
                _isJobScheduled = true;
                return this;
            }

            public void SetInterfaceBinder(Action<IContainerBuilder> binder)
            {
                _interfaceBinder = binder;
            }

            public void Bind(IContainerBuilder builder)
            {
                if (_interfaceBinder != null)
                {
                    _interfaceBinder(builder);
                }
                else
                {
                    // IMPORTANT: Transient is required for evade controlling system lifecycle by scope
                    builder.Register<TSystem>(Lifetime.Transient);
                }
            }

            public void Init(MorpehSystemInstallHandler handler)
            {
                if (_isJobScheduled)
                {
                    handler.AddLateSystem<TSystem>(_order);
                }
                else
                {
                    handler.AddSystem<TSystem>(_order);
                }
            }
        }

        private sealed class SystemsCollector : ISystemsOperator
        {
            public readonly List<IRegistrationEntry> Entries = new();

            public ISystemRegistration<TSystem> AddSystem<TSystem>(SystemGroupOrder order)
                where TSystem : class, ISystem
            {
                var reg = new SystemRegistration<TSystem>(order);
                Entries.Add(reg);
                return reg;
            }
        }

        private List<IRegistrationEntry> _entries;

        protected abstract void Configure(ISystemsOperator installer);
        protected virtual void LateConfigure(ISystemsOperator initializer) { }

        private List<IRegistrationEntry> GetEntries()
        {
            if (_entries == null)
            {
                var collector = new SystemsCollector();
                Configure(collector);
                _entries = collector.Entries;
            }
            return _entries;
        }

        public void InstallDependencies(IContainerBuilder builder)
        {
            foreach (var entry in GetEntries())
            {
                entry.Bind(builder);
            }
        }

        public void Initialize(IObjectResolver resolver)
        {
            var handler = resolver.Resolve<MorpehSystemInstallHandler>();
            foreach (var entry in GetEntries())
            {
                entry.Init(handler);
            }
        }

        public void LateInitialize(IObjectResolver resolver)
        {
            var collector = new SystemsCollector();
            LateConfigure(collector);

            var handler = resolver.Resolve<MorpehSystemInstallHandler>();
            foreach (var entry in collector.Entries)
            {
                entry.Init(handler);
            }
        }
    }

    public static class SystemRegistrationExtensions
    {
        public static FeatureSystemsInstallQueue.ISystemRegistration<TSystem> AsInterface<TSystem, TInterface>(
            this FeatureSystemsInstallQueue.ISystemRegistration<TSystem> registration)
            where TSystem : class, ISystem, TInterface
        {
            registration.SetInterfaceBinder(builder =>
            {
                builder.Register<TSystem>(Lifetime.Transient).Keyed(FeatureSystemsInstallQueue.FACTORY_KEY);
                builder.Register<InterfacedSystemFactory<TSystem, TInterface>>(Lifetime.Singleton);

                // interface factory is required to evade double-dispose problem (by world and by scope simultaneously)

                builder.Register<TSystem>(
                    container => container.Resolve<InterfacedSystemFactory<TSystem, TInterface>>().ResolveSystem(),
                    Lifetime.Transient);

                builder.Register<TInterface>(
                    container => container.Resolve<InterfacedSystemFactory<TSystem, TInterface>>().ResolveInterface(),
                    Lifetime.Transient);
            });

            return registration;
        }
    }
}
