using System.Collections.Generic;
using VContainer;
using Scellecs.Morpeh;
using ZE.MechBattle.Ecs;
using Unity.Mathematics;
using ZE.MechBattle.Units;

namespace ZE.MechBattle
{
    public class UnitsFactory : IEntityCreationFactory
    {
        private enum CachedResultMode : byte { Undefined, NoConfigPresented, CachedConfig }
        private readonly Dictionary<UnitKey, CachedUnitCompositeApplier> _compositeCachedAppliers = new();

        private readonly TransformAspectHandler _transformAspectHandler;
        private readonly ViewFactory _viewFactory;
        private readonly StringDataDictionary _stringDataDictionary;
        private readonly IUnitConfigsList _unitConfigs;

        private readonly List<IUnitFeatureApplier> _unitFeatureAppliers;

        private readonly Stash<MoveSpeedComponent> _moveSpeeds;
        private readonly Stash<NavigationAgentComponent> _navigationAgents;
        private readonly Stash<UnitTag> _unitTags;
        
        private readonly Stash<HealthComponent> _healthComponents;
        private readonly Stash<UnitKeyComponent> _unitKeys;
        private readonly Stash<CalculateTrianglePositionTag> _calculateTrianglePosTags;
        private readonly Stash<TargetDataComponent> _targetData;


        [Inject]
        public UnitsFactory(
            World world, 
            TransformAspectHandler transformAspectHandler,
            ViewFactory viewFactory,
            StringDataDictionary stringDataDictionary,
            IUnitConfigsList unitConfigsList,
            IEnumerable<IUnitFeatureApplier> unitFeatureAppliers)
        {
            _transformAspectHandler = transformAspectHandler;
            _unitConfigs = unitConfigsList;
            _viewFactory = viewFactory;
            _stringDataDictionary = stringDataDictionary;

            
            if (unitFeatureAppliers != null)
            {
                _unitFeatureAppliers = new(8);
                foreach (var unitFeatureApplier in unitFeatureAppliers)
                {
                    _unitFeatureAppliers.Add(unitFeatureApplier);
                }
            }
            else
            {
                _unitFeatureAppliers = new(0);
            }
            

            _moveSpeeds = world.GetStash<MoveSpeedComponent>();
            _navigationAgents = world.GetStash<NavigationAgentComponent>();            
            _healthComponents = world.GetStash<HealthComponent>();
            _unitKeys = world.GetStash<UnitKeyComponent>();
            _calculateTrianglePosTags = world.GetStash<CalculateTrianglePositionTag>();
            _targetData = world.GetStash<TargetDataComponent>();
            _unitTags = world.GetStash<UnitTag>();
        }

        public Entity Build(string unitId, RigidTransform point)
        {
            var id = _stringDataDictionary.StringToKey(unitId);
            return Build(new UnitKey(id), point);
        }

        public Entity Build(UnitKey unitKey, RigidTransform point)
        {
            if (!_unitConfigs.TryGetUnitConfig(unitKey, out var unitConfig))
            {
                UnityEngine.Debug.LogError($"no config for {_stringDataDictionary.GetStringByKey(unitKey.Id)}");
                return default;
            }

            var entity = _viewFactory.CreateViewEntity(unitConfig.ViewKey);
            _transformAspectHandler.MoveToPoint(entity, point);

            Setup(entity, unitConfig, unitKey);
               
            return entity;
        }
    

        private void Setup(Entity entity, IUnitConfig unitConfig, UnitKey unitKey) 
        {
            _unitTags.Add(entity);
            _unitKeys.Add(entity, new(unitKey));
            _navigationAgents.Add(entity);           

            if (unitConfig.MoveSpeed != 0f)
                _moveSpeeds.Set(entity, new() { Value = unitConfig.MoveSpeed });

            _healthComponents.Set(entity, new(unitConfig.Health));           

            _calculateTrianglePosTags.Add(entity);
            _targetData.Add(entity);


            // results caching: units are too much in numbers, with few in types, so could skip multiple checks per creation
            if (!_compositeCachedAppliers.TryGetValue(unitKey, out var compositeCachedApplier))
            {
                compositeCachedApplier = CacheAppliersIntoComposite(unitConfig);
                _compositeCachedAppliers.Add(unitKey, compositeCachedApplier);
            }
            compositeCachedApplier.Apply(entity);                
        }

        private CachedUnitCompositeApplier CacheAppliersIntoComposite(IUnitConfig config)
        {
            var compositeApplier = new CachedUnitCompositeApplier();
            foreach (var applier in _unitFeatureAppliers)
            {
                if (applier.TryCacheApplier(config, out var cachedApplier))
                    compositeApplier.Add(cachedApplier);
            }
            return compositeApplier;
        }
       
    }
}
