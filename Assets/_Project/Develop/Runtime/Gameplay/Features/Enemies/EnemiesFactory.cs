using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies
{
    public class EnemiesFactory
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly BrainsFactory _brainsFactory;

        public EnemiesFactory(DIContainer container)
        {
            _entitiesFactory = container.Resolve<EntitiesFactory>();
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
            _brainsFactory = container.Resolve<BrainsFactory>();
        }

        public Entity Create(Vector3 position, EnemyConfig config, Entity target)
        {
            Entity entity = _entitiesFactory.CreateEnemy(position, config);

            _brainsFactory.CreateEnemyBrain(
                entity,
                target,
                config.ExplosionDistance);

            _entitiesLifeContext.Add(entity);

            return entity;
        }
    }
}