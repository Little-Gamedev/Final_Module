using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.CommonViews;
using Assets._Project.Develop.Runtime.UI.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Wallet
{
    public class WalletPresenter : IPresenter
    {
        private readonly WalletService _walletService;
        private readonly ProjectPresentersFactory _presentersFactory;
        private readonly ViewsFactory _viewsFactory;

        private readonly IconTextListView _view;

        private readonly List<CurrencyPresenter> _currencyPresenters = new();

        public WalletPresenter(
            WalletService walletService,
            ProjectPresentersFactory presentersFactory,
            ViewsFactory viewsFactory,
            IconTextListView view)
        {
            _walletService = walletService;
            _presentersFactory = presentersFactory;
            _viewsFactory = viewsFactory;
            _view = view;
        }

        public void Initialize()
        {
            foreach (CurrencyTypes currencyType in _walletService.AvailableCurrencies)
                CreateCurrency(currencyType);
        }

        public void Dispose()
        {
            foreach (CurrencyPresenter currencyPresenter in _currencyPresenters)
            {
                currencyPresenter.Dispose();

                _view.Remove(currencyPresenter.View);

                _viewsFactory.Release(currencyPresenter.View);
            }

            _currencyPresenters.Clear();
        }

        private void CreateCurrency(CurrencyTypes currencyType)
        {
            IconTextView currencyView =
                _viewsFactory.Create<IconTextView>(ViewIDs.CurrencyView);

            _view.Add(currencyView);

            if (currencyType == CurrencyTypes.Diamond)
                currencyView.SetIconColor(Color.white);

            CurrencyPresenter currencyPresenter =
                _presentersFactory.CreateCurrencyPresenter(
                    currencyView,
                    currencyType);

            currencyPresenter.Initialize();

            _currencyPresenters.Add(currencyPresenter);
        }
    }
}