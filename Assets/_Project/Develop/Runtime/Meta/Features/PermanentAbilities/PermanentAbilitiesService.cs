using Assets._Project.Develop.Runtime.Configs.Meta.PermanentAbilities;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagement;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Meta.Features.PermanentAbilities
{
    public class PermanentAbilitiesService :
        IDataReader<PlayerData>,
        IDataWriter<PlayerData>
    {
        private readonly WalletService _walletService;
        private readonly PlayerDataProvider _playerDataProvider;
        private readonly ConfigsProviderService _configsProviderService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private readonly List<PermanentAbilityTypes> _purchasedAbilities = new();

        public PermanentAbilitiesService(
            WalletService walletService,
            PlayerDataProvider playerDataProvider,
            ConfigsProviderService configsProviderService,
            ICoroutinesPerformer coroutinesPerformer)
        {
            _walletService = walletService;
            _playerDataProvider = playerDataProvider;
            _configsProviderService = configsProviderService;
            _coroutinesPerformer = coroutinesPerformer;

            _playerDataProvider.RegisterReader(this);
            _playerDataProvider.RegisterWriter(this);
        }

        public event Action<PermanentAbilityTypes> Purchased;

        private PermanentAbilitiesConfig Config =>
            _configsProviderService.GetConfig<PermanentAbilitiesConfig>();

        public bool IsPurchased(PermanentAbilityTypes type)
        {
            return _purchasedAbilities.Contains(type);
        }

        public int GetPrice(PermanentAbilityTypes type)
        {
            return Config.GetPrice(type);
        }

        public bool CanBuy(PermanentAbilityTypes type)
        {
            if (IsPurchased(type))
                return false;

            int price = GetPrice(type);

            return _walletService.Enough(CurrencyTypes.Diamond, price);
        }

        public bool TryBuy(PermanentAbilityTypes type)
        {
            if (CanBuy(type) == false)
                return false;

            int price = GetPrice(type);

            _purchasedAbilities.Add(type);

            _walletService.Spend(CurrencyTypes.Diamond, price);

            _coroutinesPerformer.StartPerform(_playerDataProvider.Save());

            Purchased?.Invoke(type);

            return true;
        }

        public void ReadFrom(PlayerData data)
        {
            _purchasedAbilities.Clear();

            if (data.PurchasedAbilities == null)
                return;

            _purchasedAbilities.AddRange(data.PurchasedAbilities);
        }

        public void WriteTo(PlayerData data)
        {
            data.PurchasedAbilities =
                new List<PermanentAbilityTypes>(_purchasedAbilities);
        }
    }
}