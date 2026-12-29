using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameplayStatesContext : IDisposable
    {
        private readonly GameplayStatesFactory _gameplayStatesFactory;

        private readonly ReactiveVariable<int> _remainingRestSeconds = new();

        private GameplayStateMachine _gameplayStateMachine;
        private RestTimeElapsedCondition _restTimeElapsedCondition;

        private bool _isRunning;

        public GameplayStatesContext(GameplayStatesFactory gameplayStatesFactory)
        {
            _gameplayStatesFactory = gameplayStatesFactory;
        }

        public IReadOnlyVariable<int> RemainingRestSeconds => _remainingRestSeconds;

        public void Run(Entity building)
        {
            if (_gameplayStateMachine != null)
                throw new InvalidOperationException("Игровая машина состояний уже создана");

            _gameplayStateMachine = _gameplayStatesFactory.CreateGameplayStateMachine(
                building,
                out _restTimeElapsedCondition);

            _gameplayStateMachine.Enter();

            _isRunning = true;

            UpdateRemainingRestSeconds();
        }

        public void Update(float deltaTime)
        {
            if (_isRunning == false)
                return;

            _gameplayStateMachine.Update(deltaTime);

            if (_isRunning)
                UpdateRemainingRestSeconds();
        }

        public void Dispose()
        {
            _isRunning = false;

            _gameplayStateMachine?.Dispose();

            _gameplayStateMachine = null;
            _restTimeElapsedCondition = null;
        }

        private void UpdateRemainingRestSeconds()
        {
            _remainingRestSeconds.Value = _restTimeElapsedCondition.RemainingSeconds;
        }
    }
}