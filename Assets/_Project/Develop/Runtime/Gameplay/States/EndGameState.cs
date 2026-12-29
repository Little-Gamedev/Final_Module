using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using System.Collections;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public abstract class EndGameState : State, IUpdatableState
    {
        private readonly IInputService _inputService;
        private readonly PlayerDataProvider _playerDataProvider;
        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private bool _isActive;
        private bool _isSwitchingScene;

        protected EndGameState(
            IInputService inputService,
            PlayerDataProvider playerDataProvider,
            SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer)
        {
            _inputService = inputService;
            _playerDataProvider = playerDataProvider;
            _sceneSwitcherService = sceneSwitcherService;
            _coroutinesPerformer = coroutinesPerformer;
        }

        public override void Enter()
        {
            base.Enter();

            _isActive = true;
            _isSwitchingScene = false;

            _inputService.IsEnabled = false;

            ApplyResult();

            _coroutinesPerformer.StartPerform(SaveAndShowPopup());
        }

        public override void Exit()
        {
            _isActive = false;

            _inputService.IsEnabled = true;

            base.Exit();
        }

        public void Update(float deltaTime)
        {
        }

        protected abstract void ApplyResult();

        protected abstract void ShowPopup();

        protected void ReturnToMainMenu()
        {
            if (_isSwitchingScene || _isActive == false)
                return;

            _isSwitchingScene = true;

            _coroutinesPerformer.StartPerform(
                _sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu));
        }

        protected void RestartLevel(int levelNumber)
        {
            if (_isSwitchingScene || _isActive == false)
                return;

            _isSwitchingScene = true;

            GameplayInputArgs inputArgs = new GameplayInputArgs(levelNumber);

            _coroutinesPerformer.StartPerform(
                _sceneSwitcherService.ProcessSwitchTo(
                    Scenes.Gameplay,
                    inputArgs));
        }

        private IEnumerator SaveAndShowPopup()
        {
            yield return _playerDataProvider.Save();

            if (_isActive)
                ShowPopup();
        }
    }
}