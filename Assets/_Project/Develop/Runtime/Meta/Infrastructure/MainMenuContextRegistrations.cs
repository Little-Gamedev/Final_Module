using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.MainMenu;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagement;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Meta.Infrastructure
{
    public class MainMenuContextRegistrations
    {
        public static void Process(DIContainer container)
        {
            container.RegisterAsSingle(CreateMainMenuUIRoot).NonLazy();

            container.RegisterAsSingle(CreateMainMenuPresentersFactory);
            container.RegisterAsSingle(CreateMainMenuPopupService);

            container.RegisterAsSingle(CreateMainMenuScreenPresenter).NonLazy();
        }

        private static UIRoot CreateMainMenuUIRoot(DIContainer container)
        {
            ResourcesAssetsLoader resourcesAssetsLoader =
                container.Resolve<ResourcesAssetsLoader>();

            UIRoot mainMenuUIRootPrefab = resourcesAssetsLoader
                .Load<UIRoot>("UI/MainMenu/MainMenuUIRoot");

            return Object.Instantiate(mainMenuUIRootPrefab);
        }

        private static MainMenuPresentersFactory CreateMainMenuPresentersFactory(
            DIContainer container)
        {
            return new MainMenuPresentersFactory(container);
        }

        private static MainMenuPopupService CreateMainMenuPopupService(
            DIContainer container)
        {
            return new MainMenuPopupService(
                container.Resolve<ViewsFactory>(),
                container.Resolve<UIRoot>(),
                container.Resolve<MainMenuPresentersFactory>());
        }

        private static MainMenuScreenPresenter CreateMainMenuScreenPresenter(
            DIContainer container)
        {
            UIRoot uiRoot = container.Resolve<UIRoot>();

            MainMenuScreenView view = container
                .Resolve<ViewsFactory>()
                .Create<MainMenuScreenView>(
                    ViewIDs.MainMenuScreenView,
                    uiRoot.HUDLayer);

            MainMenuScreenPresenter presenter = container
                .Resolve<MainMenuPresentersFactory>()
                .CreateMainMenuScreen(view);

            return presenter;
        }
    }
}