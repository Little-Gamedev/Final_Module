using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Mines
{
    public class MinePlacementService
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly WalletService _walletService;
        private readonly MineConfig _mineConfig;

        public MinePlacementService(
            EntitiesFactory entitiesFactory,
            EntitiesLifeContext entitiesLifeContext,
            WalletService walletService,
            MineConfig mineConfig)
        {
            _entitiesFactory = entitiesFactory;
            _entitiesLifeContext = entitiesLifeContext;
            _walletService = walletService;
            _mineConfig = mineConfig;
        }

        public bool TryPlace(Vector3 position)
        {
            if (_walletService.Enough(CurrencyTypes.Gold, _mineConfig.Price) == false)
                return false;

            Entity mine = _entitiesFactory.CreateMine(position, _mineConfig);

            _entitiesLifeContext.Add(mine);

            _walletService.Spend(CurrencyTypes.Gold, _mineConfig.Price);

            return true;
        }
    }
}