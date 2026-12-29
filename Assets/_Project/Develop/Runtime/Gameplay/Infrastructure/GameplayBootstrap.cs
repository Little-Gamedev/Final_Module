using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.UI.Gameplay;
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
        private GameplayStatesContext _gameplayStatesContext;

        private GameplayScreenPresenter _screenPresenter;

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
            _gameplayStatesContext = _container.Resolve<GameplayStatesContext>();

            _screenPresenter = _container.Resolve<GameplayScreenPresenter>();

            yield break;
        }

        public override void Run()
        {
            EntitiesFactory entitiesFactory = _container.Resolve<EntitiesFactory>();

            LevelConfig levelConfig = _container.Resolve<LevelConfig>();

            _building = entitiesFactory.CreateBuilding(
                Vector3.zero,
                levelConfig.BuildingHealth);

            _entitiesLifeContext.Add(_building);

            _screenPresenter.ShowBuildingHealth(_building);

            _gameplayStatesContext.Run(_building);
        }

        private void Update()
        {
            _brainsContext?.Update(Time.deltaTime);
            _entitiesLifeContext?.Update(Time.deltaTime);
            _gameplayStatesContext?.Update(Time.deltaTime);
        }
    }
}