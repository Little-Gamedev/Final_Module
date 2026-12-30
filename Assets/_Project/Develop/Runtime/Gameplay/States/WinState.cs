using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Meta.Features.GameStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class WinState : EndGameState
    {
        private readonly GameStatsService _gameStatsService;
        private readonly WalletService _walletService;
        private readonly GameplayPopupService _popupService;

        private readonly int _goldReward;
        private readonly int _diamondReward;

        public WinState(
            IInputService inputService,
            GameStatsService gameStatsService,
            WalletService walletService,
            int goldReward,
            int diamondReward,
            PlayerDataProvider playerDataProvider,
            SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer,
            GameplayPopupService popupService)
            : base(
                inputService,
                playerDataProvider,
                sceneSwitcherService,
                coroutinesPerformer)
        {
            _gameStatsService = gameStatsService;
            _walletService = walletService;
            _goldReward = goldReward;
            _diamondReward = diamondReward;
            _popupService = popupService;
        }

        protected override void ApplyResult()
        {
            _gameStatsService.AddWin();

            _walletService.Add(CurrencyTypes.Gold, _goldReward);

            _walletService.Add(CurrencyTypes.Diamond, _diamondReward);
        }

        protected override void ShowPopup()
        {
            _popupService.OpenWinPopup(
                _goldReward,
                _diamondReward,
                ReturnToMainMenu);
        }
    }
}