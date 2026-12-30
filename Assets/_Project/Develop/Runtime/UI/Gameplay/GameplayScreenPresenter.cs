using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.Gameplay.HealthDisplay;
using Assets._Project.Develop.Runtime.UI.Gameplay.Placement;
using Assets._Project.Develop.Runtime.UI.Gameplay.Waves;
using Assets._Project.Develop.Runtime.UI.Wallet;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayScreenPresenter : IPresenter
    {
        private readonly GameplayScreenView _screen;

        private readonly GameplayPresentersFactory _gameplayPresentersFactory;
        private readonly ProjectPresentersFactory _projectPresentersFactory;

        private readonly List<IPresenter> _childPresenters = new();

        public GameplayScreenPresenter(
            GameplayScreenView screen,
            GameplayPresentersFactory gameplayPresentersFactory,
            ProjectPresentersFactory projectPresentersFactory)
        {
            _screen = screen;
            _gameplayPresentersFactory = gameplayPresentersFactory;
            _projectPresentersFactory = projectPresentersFactory;
        }

        public void Initialize()
        {
            CreateWallet();
            CreateWaveNumber();
            CreateRestTimer();
            CreatePlacementPanel();

            foreach (IPresenter presenter in _childPresenters)
                presenter.Initialize();
        }

        public void ShowBuildingHealth(Entity building)
        {
            EntityHealthPresenter healthPresenter = _gameplayPresentersFactory
                .CreateEntityHealthPresenter(building, _screen.BuildingHealthBar);

            _childPresenters.Add(healthPresenter);

            healthPresenter.Initialize();
        }

        public void Dispose()
        {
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

        private void CreateWaveNumber()
        {
            WavePresenter wavePresenter = _gameplayPresentersFactory
                .CreateWavePresenter(_screen.WaveNumberView);

            _childPresenters.Add(wavePresenter);
        }

        private void CreateRestTimer()
        {
            RestTimerPresenter restTimerPresenter = _gameplayPresentersFactory
                .CreateRestTimerPresenter(_screen.RestTimerView);

            _childPresenters.Add(restTimerPresenter);
        }

        private void CreatePlacementPanel()
        {
            PlacementPresenter placementPresenter = _gameplayPresentersFactory
                .CreatePlacementPresenter(_screen.PlacementPanelView);

            _childPresenters.Add(placementPresenter);
        }
    }
}