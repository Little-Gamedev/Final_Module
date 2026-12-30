using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.GameStats;
using Assets._Project.Develop.Runtime.UI.Wallet;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class MainMenuScreenPresenter : IPresenter
    {
        private readonly MainMenuScreenView _screen;

        private readonly ProjectPresentersFactory _projectPresentersFactory;
        private readonly MainMenuPopupService _mainMenuPopupService;

        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private readonly LevelsListConfig _levelsListConfig;

        private readonly List<IPresenter> _childPresenters = new();

        private bool _isShopOpen;

        public MainMenuScreenPresenter(
            MainMenuScreenView screen,
            ProjectPresentersFactory projectPresentersFactory,
            MainMenuPopupService mainMenuPopupService,
            SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer,
            LevelsListConfig levelsListConfig)
        {
            _screen = screen;
            _projectPresentersFactory = projectPresentersFactory;
            _mainMenuPopupService = mainMenuPopupService;
            _sceneSwitcherService = sceneSwitcherService;
            _coroutinesPerformer = coroutinesPerformer;
            _levelsListConfig = levelsListConfig;
        }

        public void Initialize()
        {
            _screen.PlayButtonClicked += OnPlayButtonClicked;
            _screen.ShopButtonClicked += OnShopButtonClicked;

            CreateWallet();
            CreateGameStats();

            foreach (IPresenter presenter in _childPresenters)
                presenter.Initialize();
        }

        public void Dispose()
        {
            _screen.PlayButtonClicked -= OnPlayButtonClicked;
            _screen.ShopButtonClicked -= OnShopButtonClicked;

            foreach (IPresenter presenter in _childPresenters)
                presenter.Dispose();

            _childPresenters.Clear();
        }

        private void CreateWallet()
        {
            WalletPresenter walletPresenter = _projectPresentersFactory
                .CreateWalletPresenter(_screen.WalletView);

            _childPresenters.Add(walletPresenter);
        }

        private void CreateGameStats()
        {
            GameStatsPresenter gameStatsPresenter = _projectPresentersFactory
                .CreateGameStatsPresenter(_screen.WinsView, _screen.LossesView);

            _childPresenters.Add(gameStatsPresenter);
        }

        private void OnPlayButtonClicked()
        {
            if (_isShopOpen)
                return;

            int levelNumber = _levelsListConfig.GetRandomLevelNumber();

            _coroutinesPerformer.StartPerform(
                _sceneSwitcherService.ProcessSwitchTo(
                    Scenes.Gameplay,
                    new GameplayInputArgs(levelNumber)));
        }

        private void OnShopButtonClicked()
        {
            if (_isShopOpen)
                return;

            _isShopOpen = true;

            _mainMenuPopupService.OpenAbilityShopPopup(OnShopClosed);
        }

        private void OnShopClosed()
        {
            _isShopOpen = false;
        }
    }
}