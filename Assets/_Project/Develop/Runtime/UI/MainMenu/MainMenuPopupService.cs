using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.MainMenu.AbilitiesShop;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.MainMenu
{
    public class MainMenuPopupService : PopupService
    {
        private readonly UIRoot _uiRoot;
        private readonly MainMenuPresentersFactory _mainMenuPresentersFactory;

        public MainMenuPopupService(
            ViewsFactory viewsFactory,
            UIRoot uiRoot,
            MainMenuPresentersFactory mainMenuPresentersFactory)
            : base(viewsFactory)
        {
            _uiRoot = uiRoot;
            _mainMenuPresentersFactory = mainMenuPresentersFactory;
        }

        protected override Transform PopupLayer => _uiRoot.PopupsLayer;

        public AbilityShopPopupPresenter OpenAbilityShopPopup(
            Action closedCallback = null)
        {
            AbilityShopPopupView view = ViewsFactory
                .Create<AbilityShopPopupView>(
                    ViewIDs.AbilityShopPopup,
                    PopupLayer);

            AbilityShopPopupPresenter popup = _mainMenuPresentersFactory
                .CreateAbilityShopPopupPresenter(view);

            OnPopupCreated(popup, view, closedCallback);

            return popup;
        }
    }
}