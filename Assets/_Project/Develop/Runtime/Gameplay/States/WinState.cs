using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Meta.Features.GameStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class WinState : EndGameState
    {
        private readonly GameStatsService _gameStatsService;
        private readonly WalletService _walletService;

        private readonly int _goldReward;

        public WinState(
            IInputService inputService,
            GameStatsService gameStatsService,
            WalletService walletService,
            int goldReward,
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
            _walletService = walletService;
            _goldReward = goldReward;
        }

        protected override void ApplyResult()
        {
            _gameStatsService.AddWin();

            _walletService.Add(CurrencyTypes.Gold, _goldReward);
        }
    }
}