using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayBootstrap : SceneBootstrap
    {
        private DIContainer _container;
        private GameplayInputArgs _inputArgs;

        private EntitiesLifeContext _entitiesLifeContext;

        private Entity _building;
        private Entity _testEnemy;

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

            yield break;
        }

        public override void Run()
        {
            EntitiesFactory entitiesFactory = _container.Resolve<EntitiesFactory>();
            EnemiesFactory enemiesFactory = _container.Resolve<EnemiesFactory>();

            LevelConfig levelConfig = _container.Resolve<LevelConfig>();

            _building = entitiesFactory.CreateBuilding(Vector3.zero, levelConfig.BuildingHealth);

            _entitiesLifeContext.Add(_building);

            _testEnemy = enemiesFactory.Create(
                new Vector3(8, 0, 0),
                levelConfig.EnemyConfig);
        }

        private void Update()
        {
            _entitiesLifeContext?.Update(Time.deltaTime);

            if (_testEnemy == null || _testEnemy.IsInit == false)
                return;

            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                _testEnemy.TakeDamageRequest.Invoke(25);
        }
    }
}