using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Cooldown;
using Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Projectile;
using Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Shoot;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosion;
using Assets._Project.Develop.Runtime.Gameplay.Features.LifeCycle;
using Assets._Project.Develop.Runtime.Gameplay.Features.Mines;
using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.RotationFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.ToxicPuddles;
using Assets._Project.Develop.Runtime.Gameplay.Features.Waves;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.EntitiesCore
{
    public class EntitiesFactory
    {
        private const int MineContactsBufferSize = 16;

        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly MonoEntitiesFactory _monoEntitiesFactory;
        private readonly CollidersRegistryService _collidersRegistryService;
        private readonly ExplosionService _explosionService;
        private readonly WaveProviderService _waveProviderService;

        public EntitiesFactory(DIContainer container)
        {
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
            _monoEntitiesFactory = container.Resolve<MonoEntitiesFactory>();
            _collidersRegistryService = container.Resolve<CollidersRegistryService>();
            _explosionService = container.Resolve<ExplosionService>();
            _waveProviderService = container.Resolve<WaveProviderService>();
        }

        public Entity CreateBuilding(Vector3 position, float health)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/Building");

            AddHealthComponents(entity, health);
            AddHealthSystems(entity);

            return entity;
        }

        public Entity CreateEnemy(Vector3 position, EnemyConfig config)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, config.PrefabPath);

            entity.AddIsEnemy();

            AddHealthComponents(entity, config.MaxHealth);
            AddMovementComponents(entity, config.MoveSpeed);
            AddRotationComponents(entity, config.RotationSpeed);
            AddExplosionComponents(entity, config.ExplosionDamage);
            AddEnemyDeathComponents(entity, config.DeathProcessTime);

            AddEnemySystems(entity);

            return entity;
        }

        public Entity CreateShooterEnemy(
            Vector3 position,
            ShooterEnemyConfig config,
            Entity target)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, config.PrefabPath);

            entity.AddIsEnemy();

            AddHealthComponents(entity, config.MaxHealth);
            AddMovementComponents(entity, config.MoveSpeed);
            AddRotationComponents(entity, config.RotationSpeed);
            AddEnemyDeathComponents(entity, config.DeathProcessTime);

            AddShootingComponents(
                entity,
                target,
                config.ProjectileDamage,
                config.ProjectileSpeed,
                config.AttackInterval);

            AddEnemySystems(entity);
            AddShootingSystems(entity);

            return entity;
        }

        public Entity CreateMine(Vector3 position, MineConfig config)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, config.PrefabPath);

            AddMineComponents(entity, config);
            AddMineSystems(entity);

            return entity;
        }

        public Entity CreateTurret(Vector3 position, TurretConfig config)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, config.PrefabPath);

            entity.AddIsDead();

            AddRotationComponents(entity, config.RotationSpeed);

            AddShootingComponents(
                entity,
                null,
                config.ProjectileDamage,
                config.ProjectileSpeed,
                config.AttackInterval);

            entity.AddSystem(new RigidbodyRotationSystem());

            AddShootingSystems(entity);

            return entity;
        }

        public Entity CreateToxicPuddle(
            Vector3 position,
            ToxicPuddleConfig config)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, config.PrefabPath);

            float diameter = config.Radius * 2;

            entity.Transform.localScale = new Vector3(
                diameter,
                1,
                diameter);

            AddToxicPuddleComponents(entity, config);
            AddToxicPuddleSystems(entity);

            return entity;
        }

        public Entity CreateProjectile(
            Vector3 position,
            Entity target,
            float damage,
            float speed)
        {
            Entity entity = CreateEmpty();

            _monoEntitiesFactory.Create(entity, position, "Entities/Projectile");

            AddProjectileComponents(entity, target, damage, speed);
            AddProjectileSystems(entity);

            _entitiesLifeContext.Add(entity);

            return entity;
        }

        private void AddEnemySystems(Entity entity)
        {
            entity
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem());

            AddHealthSystems(entity);

            entity
                .AddSystem(new DeathProcessTimerSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));
        }

        private void AddShootingComponents(
            Entity entity,
            Entity target,
            float damage,
            float projectileSpeed,
            float attackInterval)
        {
            entity
                .AddCurrentTarget(new ReactiveVariable<Entity>(target))

                .AddInstantAttackDamage(new ReactiveVariable<float>(damage))
                .AddProjectileSpeed(projectileSpeed)

                .AddShootRequest()
                .AddShootEvent()

                .AddAttackCooldownInitialTime(
                    new ReactiveVariable<float>(attackInterval))
                .AddAttackCooldownCurrentTime()
                .AddInAttackCooldown();
        }

        private void AddShootingSystems(Entity entity)
        {
            entity
                .AddSystem(new InstantShootSystem(this))
                .AddSystem(new AttackCooldownTimerSystem());
        }

        private void AddProjectileComponents(
            Entity entity,
            Entity target,
            float damage,
            float speed)
        {
            entity
                .AddIsDead()

                .AddCurrentTarget(new ReactiveVariable<Entity>(target))
                .AddInstantAttackDamage(new ReactiveVariable<float>(damage));

            AddMovementComponents(entity, speed);

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value));

            entity.AddMustSelfRelease(mustSelfRelease);
        }

        private void AddProjectileSystems(Entity entity)
        {
            entity
                .AddSystem(new ProjectileFlightSystem(_waveProviderService))
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));
        }

        private void AddMineComponents(Entity entity, MineConfig config)
        {
            entity
                .AddMineTriggerRadius(config.TriggerRadius)
                .AddMineExplosionConfig(config.ExplosionConfig)

                .AddMineExplosionRequest()
                .AddHasExploded()

                .AddContactsDetectingMask(Layers.CharactersMask)
                .AddContactCollidersBuffer(new Buffer<Collider>(MineContactsBufferSize));

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => entity.HasExploded.Value));

            entity.AddMustSelfRelease(mustSelfRelease);
        }

        private void AddMineSystems(Entity entity)
        {
            entity
                .AddSystem(new MineDetectionSystem(_collidersRegistryService))
                .AddSystem(new MineExplosionSystem(_explosionService))
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));
        }

        private void AddToxicPuddleComponents(
            Entity entity,
            ToxicPuddleConfig config)
        {
            int waveNumber = _waveProviderService.CurrentWaveNumber.Value + 1;

            entity
                .AddToxicPuddleRadius(config.Radius)
                .AddToxicPuddleDamage(config.Damage)

                .AddToxicPuddleDamageInterval(config.DamageInterval)
                .AddToxicPuddleDamageCurrentTime()

                .AddToxicPuddleWaveNumber(waveNumber);

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() =>
                    _waveProviderService.CurrentWaveNumber.Value >=
                    entity.ToxicPuddleWaveNumber))
                .Add(new FuncCondition(() =>
                    _waveProviderService.InProcess == false));

            entity.AddMustSelfRelease(mustSelfRelease);
        }

        private void AddToxicPuddleSystems(Entity entity)
        {
            entity
                .AddSystem(new ToxicPuddleDamageSystem(
                    _entitiesLifeContext,
                    _waveProviderService))
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));
        }

        private void AddMovementComponents(Entity entity, float moveSpeed)
        {
            entity
                .AddMoveDirection()
                .AddMoveSpeed(new ReactiveVariable<float>(moveSpeed))
                .AddIsMoving();

            ICompositeCondition canMove = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            entity.AddCanMove(canMove);
        }

        private void AddRotationComponents(Entity entity, float rotationSpeed)
        {
            entity
                .AddRotationDirection()
                .AddRotationSpeed(new ReactiveVariable<float>(rotationSpeed));

            ICompositeCondition canRotate = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            entity.AddCanRotate(canRotate);
        }

        private void AddExplosionComponents(Entity entity, float damage)
        {
            entity
                .AddExplosionDamage(new ReactiveVariable<float>(damage))
                .AddHasExploded();
        }

        private void AddEnemyDeathComponents(Entity entity, float deathProcessTime)
        {
            entity
                .AddInDeathProcess()
                .AddDeathProcessInitialTime(
                    new ReactiveVariable<float>(deathProcessTime))
                .AddDeathProcessCurrentTime();

            ICompositeCondition canFinishDeath =
                new CompositeCondition(LogicOperations.Or)
                    .Add(new FuncCondition(() =>
                        entity.InDeathProcess.Value == false));

            if (entity.TryGetHasExploded(out ReactiveVariable<bool> hasExploded))
            {
                entity.MustDie.Add(
                    new FuncCondition(() => hasExploded.Value));

                canFinishDeath.Add(
                    new FuncCondition(() => hasExploded.Value));
            }

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value))
                .Add(canFinishDeath);

            entity.AddMustSelfRelease(mustSelfRelease);
        }

        private void AddHealthComponents(Entity entity, float maxHealth)
        {
            entity
                .AddMaxHealth(new ReactiveVariable<float>(maxHealth))
                .AddCurrentHealth(new ReactiveVariable<float>(maxHealth))

                .AddIsDead()

                .AddTakeDamageRequest()
                .AddTakeDamageEvent();

            ICompositeCondition mustDie = new CompositeCondition(LogicOperations.Or)
                .Add(new FuncCondition(() => entity.CurrentHealth.Value <= 0));

            ICompositeCondition canApplyDamage = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            entity
                .AddMustDie(mustDie)
                .AddCanApplyDamage(canApplyDamage);
        }

        private void AddHealthSystems(Entity entity)
        {
            entity
                .AddSystem(new ApplyDamageSystem())
                .AddSystem(new DeathSystem());
        }

        private Entity CreateEmpty() => new Entity();
    }
}