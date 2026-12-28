using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosion;
using Assets._Project.Develop.Runtime.Gameplay.Features.LifeCycle;
using Assets._Project.Develop.Runtime.Gameplay.Features.Mines;
using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.RotationFeature;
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

        public EntitiesFactory(DIContainer container)
        {
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
            _monoEntitiesFactory = container.Resolve<MonoEntitiesFactory>();
            _collidersRegistryService = container.Resolve<CollidersRegistryService>();
            _explosionService = container.Resolve<ExplosionService>();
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

            AddHealthComponents(entity, config.MaxHealth);
            AddMovementComponents(entity, config.MoveSpeed);
            AddRotationComponents(entity, config.RotationSpeed);
            AddExplosionComponents(entity, config.ExplosionDamage);
            AddEnemyDeathComponents(entity, config.DeathProcessTime);

            entity
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem());

            AddHealthSystems(entity);

            entity
                .AddSystem(new DeathProcessTimerSystem())
                .AddSystem(new SelfReleaseSystem(_entitiesLifeContext));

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
                .AddDeathProcessInitialTime(new ReactiveVariable<float>(deathProcessTime))
                .AddDeathProcessCurrentTime();

            entity.MustDie.Add(
                new FuncCondition(() => entity.HasExploded.Value));

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value))
                .Add(new FuncCondition(() =>
                    entity.InDeathProcess.Value == false || entity.HasExploded.Value));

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