using Assets._Project.Develop.Runtime.Configs.Meta.PermanentAbilities;
using Assets._Project.Develop.Runtime.Configs.Meta.Wallet;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentAbilities;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.UI.MainMenu.AbilitiesShop
{
    public class AbilityShopItemPresenter : IPresenter
    {
        private readonly AbilityShopItemView _view;
        private readonly PermanentAbilityTypes _type;

        private readonly PermanentAbilitiesService _abilitiesService;
        private readonly PermanentAbilitiesConfig _abilitiesConfig;

        private readonly CurrencyIconsConfig _currencyIconsConfig;
        private readonly IReadOnlyVariable<int> _diamonds;

        private IDisposable _diamondsSubscription;

        public AbilityShopItemPresenter(
            AbilityShopItemView view,
            PermanentAbilityTypes type,
            PermanentAbilitiesService abilitiesService,
            PermanentAbilitiesConfig abilitiesConfig,
            CurrencyIconsConfig currencyIconsConfig,
            IReadOnlyVariable<int> diamonds)
        {
            _view = view;
            _type = type;
            _abilitiesService = abilitiesService;
            _abilitiesConfig = abilitiesConfig;
            _currencyIconsConfig = currencyIconsConfig;
            _diamonds = diamonds;
        }

        public AbilityShopItemView View => _view;

        public void Initialize()
        {
            SetupAbilityInfo();

            _view.SetPrice(
                _abilitiesService.GetPrice(_type),
                _currencyIconsConfig.GetSpriteFor(CurrencyTypes.Diamond));

            _view.BuyClicked += OnBuyClicked;

            _abilitiesService.Purchased += OnAbilityPurchased;

            _diamondsSubscription = _diamonds.Subscribe(OnDiamondsChanged);

            UpdatePurchaseState();
        }

        public void Dispose()
        {
            _view.BuyClicked -= OnBuyClicked;

            _abilitiesService.Purchased -= OnAbilityPurchased;

            _diamondsSubscription?.Dispose();
        }

        private void SetupAbilityInfo()
        {
            switch (_type)
            {
                case PermanentAbilityTypes.BuildingHeal:
                    _view.SetTitle("Восстановление");

                    _view.SetDescription(
                        $"В начале каждой волны башня восстанавливает " +
                        $"{_abilitiesConfig.BuildingHealPercent}% максимального здоровья.");

                    break;

                case PermanentAbilityTypes.FirstStrike:
                    _view.SetTitle("Первый удар");

                    _view.SetDescription(
                        $"В начале волны первые {_abilitiesConfig.FirstStrikeEnemiesCount} " +
                        $"противника теряют {_abilitiesConfig.FirstStrikeDamagePercent}% " +
                        $"максимального здоровья.");

                    break;

                case PermanentAbilityTypes.ExplosionBoost:
                    _view.SetTitle("Усиленный взрыв");

                    _view.SetDescription(
                        $"Урон от взрыва по клику увеличивается на " +
                        $"{_abilitiesConfig.ExplosionBoostPercent}% на весь забег.");

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(_type));
            }
        }

        private void UpdatePurchaseState()
        {
            if (_abilitiesService.IsPurchased(_type))
            {
                _view.SetButtonText("КУПЛЕНО");
                _view.SetButtonInteractable(false);
                _view.SetPriceVisible(false);

                return;
            }

            bool canBuy = _abilitiesService.CanBuy(_type);

            _view.SetPriceVisible(true);
            _view.SetButtonInteractable(canBuy);

            if (canBuy)
                _view.SetButtonText("КУПИТЬ");
            else
                _view.SetButtonText("МАЛО\nАЛМАЗОВ");
        }

        private void OnBuyClicked()
        {
            if (_abilitiesService.TryBuy(_type) == false)
                UpdatePurchaseState();
        }

        private void OnDiamondsChanged(int oldValue, int newValue)
        {
            UpdatePurchaseState();
        }

        private void OnAbilityPurchased(PermanentAbilityTypes type)
        {
            if (_type == type)
                UpdatePurchaseState();
        }
    }
}