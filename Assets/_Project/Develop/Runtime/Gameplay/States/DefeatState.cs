using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Meta.Features.GameStats;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class DefeatState : EndGameState
    {
        private readonly GameStatsService _gameStatsService;
        private readonly GameplayPopupService _popupService;
        private readonly GameplayInputArgs _gameplayInputArgs;

        public DefeatState(
            IInputService inputService,
            GameStatsService gameStatsService,
            PlayerDataProvider playerDataProvider,
            SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer,
            GameplayPopupService popupService,
            GameplayInputArgs gameplayInputArgs)
            : base(
                inputService,
                playerDataProvider,
                sceneSwitcherService,
                coroutinesPerformer)
        {
            _gameStatsService = gameStatsService;
            _popupService = popupService;
            _gameplayInputArgs = gameplayInputArgs;
        }

        protected override void ApplyResult()
        {
            _gameStatsService.AddLoss();
        }

        protected override void ShowPopup()
        {
            _popupService.OpenDefeatPopup(
                ReturnToMainMenu,
                RestartCurrentLevel);
        }

        private void RestartCurrentLevel()
        {
            RestartLevel(_gameplayInputArgs.LevelNumber);
        }
    }
}