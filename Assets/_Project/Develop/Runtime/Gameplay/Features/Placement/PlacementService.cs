using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Placement
{
    public class PlacementService
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly BrainsFactory _brainsFactory;
        private readonly WalletService _walletService;
        private readonly LevelConfig _levelConfig;

        private readonly ReactiveVariable<PlacementTypes> _selectedType =
            new(PlacementTypes.Mine);

        private readonly ReactiveVariable<bool> _isEnabled = new();

        public PlacementService(
            EntitiesFactory entitiesFactory,
            EntitiesLifeContext entitiesLifeContext,
            BrainsFactory brainsFactory,
            WalletService walletService,
            LevelConfig levelConfig)
        {
            _entitiesFactory = entitiesFactory;
            _entitiesLifeContext = entitiesLifeContext;
            _brainsFactory = brainsFactory;
            _walletService = walletService;
            _levelConfig = levelConfig;
        }

        public IReadOnlyVariable<PlacementTypes> SelectedType => _selectedType;

        public IReadOnlyVariable<bool> IsEnabled => _isEnabled;

        public void Enable()
        {
            _isEnabled.Value = true;
        }

        public void Disable()
        {
            _isEnabled.Value = false;
        }

        public void Select(PlacementTypes type)
        {
            if (_isEnabled.Value == false)
                return;

            _selectedType.Value = type;
        }

        public int GetPrice(PlacementTypes type)
        {
            switch (type)
            {
                case PlacementTypes.Mine:
                    return _levelConfig.MineConfig.Price;

                case PlacementTypes.Turret:
                    return _levelConfig.TurretConfig.Price;

                case PlacementTypes.ToxicPuddle:
                    return _levelConfig.ToxicPuddleConfig.Price;

                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        public bool TryPlace(Vector3 position)
        {
            if (_isEnabled.Value == false)
                return false;

            PlacementTypes type = _selectedType.Value;

            int price = GetPrice(type);

            if (_walletService.Enough(CurrencyTypes.Gold, price) == false)
                return false;

            Entity entity = CreateEntity(type, position);

            _entitiesLifeContext.Add(entity);

            _walletService.Spend(CurrencyTypes.Gold, price);

            return true;
        }

        private Entity CreateEntity(
            PlacementTypes type,
            Vector3 position)
        {
            switch (type)
            {
                case PlacementTypes.Mine:
                    return _entitiesFactory.CreateMine(
                        position,
                        _levelConfig.MineConfig);

                case PlacementTypes.Turret:
                    return CreateTurret(position);

                case PlacementTypes.ToxicPuddle:
                    return _entitiesFactory.CreateToxicPuddle(
                        position,
                        _levelConfig.ToxicPuddleConfig);

                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        private Entity CreateTurret(Vector3 position)
        {
            Entity turret = _entitiesFactory.CreateTurret(
                position,
                _levelConfig.TurretConfig);

            _brainsFactory.CreateTurretBrain(turret);

            return turret;
        }
    }
}