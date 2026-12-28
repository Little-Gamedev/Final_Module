using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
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

            _inputService.IsEnabled = false;

            ApplyResult();

            _coroutinesPerformer.StartPerform(SaveAndReturnToMainMenu());
        }

        public override void Exit()
        {
            base.Exit();

            _inputService.IsEnabled = true;
        }

        public void Update(float deltaTime)
        {
        }

        protected abstract void ApplyResult();

        private IEnumerator SaveAndReturnToMainMenu()
        {
            yield return _playerDataProvider.Save();

            yield return null;

            yield return _sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu);
        }
    }
}