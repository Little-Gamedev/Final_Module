using Assets._Project.Develop.Runtime.Meta.Features.PermanentAbilities;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.Wallet;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.UI.MainMenu.AbilitiesShop
{
    public class AbilityShopPopupPresenter : PopupPresenterBase
    {
        private readonly AbilityShopPopupView _view;

        private readonly ViewsFactory _viewsFactory;
        private readonly MainMenuPresentersFactory _mainMenuPresentersFactory;
        private readonly ProjectPresentersFactory _projectPresentersFactory;

        private readonly List<AbilityShopItemPresenter> _itemPresenters = new();

        private CurrencyPresenter _diamondsPresenter;

        public AbilityShopPopupPresenter(
            AbilityShopPopupView view,
            ViewsFactory viewsFactory,
            MainMenuPresentersFactory mainMenuPresentersFactory,
            ProjectPresentersFactory projectPresentersFactory)
        {
            _view = view;
            _viewsFactory = viewsFactory;
            _mainMenuPresentersFactory = mainMenuPresentersFactory;
            _projectPresentersFactory = projectPresentersFactory;
        }

        protected override PopupViewBase PopupView => _view;

        public override void Initialize()
        {
            base.Initialize();

            CreateDiamonds();

            foreach (PermanentAbilityTypes type in Enum.GetValues(typeof(PermanentAbilityTypes)))
                CreateAbilityItem(type);
        }

        public override void Dispose()
        {
            foreach (AbilityShopItemPresenter presenter in _itemPresenters)
            {
                presenter.Dispose();

                _view.ItemsListView.Remove(presenter.View);

                _viewsFactory.Release(presenter.View);
            }

            _itemPresenters.Clear();

            _diamondsPresenter?.Dispose();

            base.Dispose();
        }

        private void CreateDiamonds()
        {
            _diamondsPresenter = _projectPresentersFactory
                .CreateCurrencyPresenter(
                    _view.DiamondsView,
                    CurrencyTypes.Diamond);

            _diamondsPresenter.Initialize();
        }

        private void CreateAbilityItem(PermanentAbilityTypes type)
        {
            AbilityShopItemView itemView = _viewsFactory
                .Create<AbilityShopItemView>(ViewIDs.AbilityShopItemView);

            _view.ItemsListView.Add(itemView);

            AbilityShopItemPresenter presenter = _mainMenuPresentersFactory
                .CreateAbilityShopItemPresenter(itemView, type);

            _itemPresenters.Add(presenter);

            presenter.Initialize();
        }
    }
}