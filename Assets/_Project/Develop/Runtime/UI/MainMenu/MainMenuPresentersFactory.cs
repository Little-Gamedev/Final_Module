using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Meta.PermanentAbilities;
using Assets._Project.Develop.Runtime.Configs.Meta.Wallet;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentAbilities;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.MainMenu.AbilitiesShop;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagement;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using System;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class MainMenuPresentersFactory
    {
        private readonly DIContainer _container;

        public MainMenuPresentersFactory(DIContainer container)
        {
            _container = container;
        }

        public MainMenuScreenPresenter CreateMainMenuScreen(
            MainMenuScreenView view)
        {
            LevelsListConfig levelsListConfig = _container
                .Resolve<ConfigsProviderService>()
                .GetConfig<LevelsListConfig>();

            if (levelsListConfig == null)
                throw new InvalidOperationException(
                    "Не удалось загрузить LevelsListConfig");

            return new MainMenuScreenPresenter(
                view,
                _container.Resolve<ProjectPresentersFactory>(),
                _container.Resolve<MainMenuPopupService>(),
                _container.Resolve<SceneSwitcherService>(),
                _container.Resolve<ICoroutinesPerformer>(),
                levelsListConfig);
        }

        public AbilityShopPopupPresenter CreateAbilityShopPopupPresenter(
            AbilityShopPopupView view)
        {
            return new AbilityShopPopupPresenter(
                view,
                _container.Resolve<ViewsFactory>(),
                this,
                _container.Resolve<ProjectPresentersFactory>());
        }

        public AbilityShopItemPresenter CreateAbilityShopItemPresenter(
            AbilityShopItemView view,
            PermanentAbilityTypes type)
        {
            ConfigsProviderService configsProviderService =
                _container.Resolve<ConfigsProviderService>();

            PermanentAbilitiesConfig abilitiesConfig =
                configsProviderService.GetConfig<PermanentAbilitiesConfig>();

            CurrencyIconsConfig currencyIconsConfig =
                configsProviderService.GetConfig<CurrencyIconsConfig>();

            return new AbilityShopItemPresenter(
                view,
                type,
                _container.Resolve<PermanentAbilitiesService>(),
                abilitiesConfig,
                currencyIconsConfig,
                _container.Resolve<WalletService>().GetCurrency(CurrencyTypes.Diamond));
        }
    }
}