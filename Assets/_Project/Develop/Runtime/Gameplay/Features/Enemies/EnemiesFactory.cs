using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using System;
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

        public Entity Create(
            Vector3 position,
            EntityConfig config,
            Entity target)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            if (target == null)
                throw new ArgumentNullException(nameof(target));

            Entity entity;

            switch (config)
            {
                case EnemyConfig enemyConfig:
                    entity = _entitiesFactory.CreateEnemy(
                        position,
                        enemyConfig);

                    _brainsFactory.CreateEnemyBrain(
                        entity,
                        target,
                        enemyConfig.ExplosionDistance);

                    break;

                case ShooterEnemyConfig shooterEnemyConfig:
                    entity = _entitiesFactory.CreateShooterEnemy(
                        position,
                        shooterEnemyConfig,
                        target);

                    _brainsFactory.CreateShooterEnemyBrain(
                        entity,
                        target,
                        shooterEnemyConfig.AttackDistance);

                    break;

                default:
                    throw new ArgumentException(
                        $"Не поддерживается тип конфигурации {config.GetType()}",
                        nameof(config));
            }

            _entitiesLifeContext.Add(entity);

            return entity;
        }
    }
}