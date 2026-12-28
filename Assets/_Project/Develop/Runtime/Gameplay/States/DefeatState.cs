using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Meta.Features.GameStats;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class DefeatState : EndGameState
    {
        private readonly GameStatsService _gameStatsService;

        public DefeatState(
            IInputService inputService,
            GameStatsService gameStatsService,
            PlayerDataProvider playerDataProvider,
            SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer)
            : base(
                inputService,
                playerDataProvider,
                sceneSwitcherService,
                coroutinesPerformer)
        {
            _gameStatsService = gameStatsService;
        }

        protected override void ApplyResult()
        {
            _gameStatsService.AddLoss();
        }
    }
}