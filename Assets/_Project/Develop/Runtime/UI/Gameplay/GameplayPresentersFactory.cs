using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Gameplay.Features.Waves;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.CommonViews;
using Assets._Project.Develop.Runtime.UI.Gameplay.HealthDisplay;
using Assets._Project.Develop.Runtime.UI.Gameplay.Placement;
using Assets._Project.Develop.Runtime.UI.Gameplay.ResultsPopups;
using Assets._Project.Develop.Runtime.UI.Gameplay.Waves;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayPresentersFactory
    {
        private readonly DIContainer _container;

        public GameplayPresentersFactory(DIContainer container)
        {
            _container = container;
        }

        public GameplayScreenPresenter CreateGameplayScreenPresenter(
            GameplayScreenView view)
        {
            return new GameplayScreenPresenter(
                view,
                _container.Resolve<GameplayPresentersFactory>(),
                _container.Resolve<ProjectPresentersFactory>());
        }

        public EntityHealthPresenter CreateEntityHealthPresenter(
            Entity entity,
            BarWithText view)
        {
            return new EntityHealthPresenter(entity, view);
        }

        public WavePresenter CreateWavePresenter(IconTextView view)
        {
            return new WavePresenter(
                view,
                _container.Resolve<WaveProviderService>());
        }

        public RestTimerPresenter CreateRestTimerPresenter(TextView view)
        {
            return new RestTimerPresenter(
                view,
                _container.Resolve<GameplayStatesContext>());
        }

        public PlacementPresenter CreatePlacementPresenter(
            PlacementPanelView view)
        {
            return new PlacementPresenter(
                view,
                _container.Resolve<PlacementService>(),
                _container.Resolve<WalletService>().GetCurrency(CurrencyTypes.Gold));
        }

        public WinPopupPresenter CreateWinPopupPresenter(
            WinPopupView view,
            int goldReward,
            int diamondReward)
        {
            return new WinPopupPresenter(
                view,
                goldReward,
                diamondReward);
        }

        public DefeatPopupPresenter CreateDefeatPopupPresenter(
            DefeatPopupView view)
        {
            return new DefeatPopupPresenter(view);
        }
    }
}