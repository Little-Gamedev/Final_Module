using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameplayStatesContext : IDisposable
    {
        private readonly GameplayStatesFactory _gameplayStatesFactory;

        private GameplayStateMachine _gameplayStateMachine;

        private bool _isRunning;

        public GameplayStatesContext(GameplayStatesFactory gameplayStatesFactory)
        {
            _gameplayStatesFactory = gameplayStatesFactory;
        }

        public void Run(Entity building)
        {
            if (_gameplayStateMachine != null)
                throw new InvalidOperationException("Игровая машина состояний уже создана");

            _gameplayStateMachine =
                _gameplayStatesFactory.CreateGameplayStateMachine(building);

            _gameplayStateMachine.Enter();

            _isRunning = true;
        }

        public void Update(float deltaTime)
        {
            if (_isRunning == false)
                return;

            _gameplayStateMachine.Update(deltaTime);
        }

        public void Dispose()
        {
            _isRunning = false;

            _gameplayStateMachine?.Dispose();
            _gameplayStateMachine = null;
        }
    }
}