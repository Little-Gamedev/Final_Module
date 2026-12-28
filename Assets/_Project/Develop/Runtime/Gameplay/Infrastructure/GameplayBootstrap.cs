using Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosion;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using System;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayBootstrap : SceneBootstrap
    {
        private DIContainer _container;
        private GameplayInputArgs _inputArgs;

        private EntitiesLifeContext _entitiesLifeContext;
        private AIBrainsContext _brainsContext;

        private GroundClickService _groundClickService;
        private ExplosionService _explosionService;

        private ExplosionConfig _playerExplosionConfig;

        private Entity _building;

        public override void ProcessRegistrations(
            DIContainer container,
            IInputSceneArgs sceneArgs = null)
        {
            _container = container;

            if (sceneArgs is not GameplayInputArgs gameplayInputArgs)
                throw new ArgumentException(
                    $"{nameof(sceneArgs)} должен иметь тип {nameof(GameplayInputArgs)}",
                    nameof(sceneArgs));

            _inputArgs = gameplayInputArgs;

            GameplayContextRegistrations.Process(_container, _inputArgs);
        }

        public override IEnumerator Initialize()
        {
            _entitiesLifeContext = _container.Resolve<EntitiesLifeContext>();
            _brainsContext = _container.Resolve<AIBrainsContext>();

            _groundClickService = _container.Resolve<GroundClickService>();
            _explosionService = _container.Resolve<ExplosionService>();

            yield break;
        }

        public override void Run()
        {
            EntitiesFactory entitiesFactory = _container.Resolve<EntitiesFactory>();
            EnemiesFactory enemiesFactory = _container.Resolve<EnemiesFactory>();

            LevelConfig levelConfig = _container.Resolve<LevelConfig>();

            _playerExplosionConfig = levelConfig.PlayerExplosionConfig;

            _building = entitiesFactory.CreateBuilding(
                Vector3.zero,
                levelConfig.BuildingHealth);

            _entitiesLifeContext.Add(_building);

            enemiesFactory.Create(
                new Vector3(8, 0, 0),
                levelConfig.EnemyConfig,
                _building);
        }

        private void Update()
        {
            ProcessPlayerInput();

            _brainsContext?.Update(Time.deltaTime);
            _entitiesLifeContext?.Update(Time.deltaTime);
        }

        private void ProcessPlayerInput()
        {
            if (_building == null || _building.IsDead.Value)
                return;

            if (_groundClickService.TryGetClickPosition(out Vector3 position) == false)
                return;

            _explosionService.Explode(position, _playerExplosionConfig);
        }
    }
}