using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.Gameplay.ResultsPopups;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayPopupService : PopupService
    {
        private readonly UIRoot _uiRoot;
        private readonly GameplayPresentersFactory _gameplayPresentersFactory;

        public GameplayPopupService(
            ViewsFactory viewsFactory,
            UIRoot uiRoot,
            GameplayPresentersFactory gameplayPresentersFactory)
            : base(viewsFactory)
        {
            _uiRoot = uiRoot;
            _gameplayPresentersFactory = gameplayPresentersFactory;
        }

        protected override Transform PopupLayer => _uiRoot.PopupsLayer;

        public WinPopupPresenter OpenWinPopup(
            int goldReward,
            int diamondReward,
            Action closedCallback = null)
        {
            WinPopupView view = ViewsFactory.Create<WinPopupView>(
                ViewIDs.WinPopup,
                PopupLayer);

            WinPopupPresenter popup = _gameplayPresentersFactory
                .CreateWinPopupPresenter(
                    view,
                    goldReward,
                    diamondReward);

            OnPopupCreated(popup, view, closedCallback);

            return popup;
        }

        public DefeatPopupPresenter OpenDefeatPopup(
            Action continueCallback,
            Action restartCallback)
        {
            DefeatPopupView view = ViewsFactory.Create<DefeatPopupView>(
                ViewIDs.DefeatPopup,
                PopupLayer);

            DefeatPopupPresenter popup = _gameplayPresentersFactory
                .CreateDefeatPopupPresenter(view);

            OnPopupCreated(popup, view, () =>
            {
                if (popup.RestartRequested)
                    restartCallback?.Invoke();
                else
                    continueCallback?.Invoke();
            });

            return popup;
        }
    }
}