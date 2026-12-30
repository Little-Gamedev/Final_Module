using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosion;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Gameplay.Features.Waves;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagement;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagement;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayContextRegistrations
    {
        public static void Process(DIContainer container, GameplayInputArgs args)
        {
            container.RegisterAsSingle(c => args);

            container.RegisterAsSingle(c => GetLevelConfig(c, args)).NonLazy();

            container.RegisterAsSingle<IInputService>(CreateDesktopInput);
            container.RegisterAsSingle(CreateGroundClickService);

            container.RegisterAsSingle(CreateEntitiesFactory);
            container.RegisterAsSingle(CreateEntitiesLifeContext);
            container.RegisterAsSingle(CreateCollidersRegistryService);

            container.RegisterAsSingle(CreateMonoEntitiesFactory).NonLazy();

            container.RegisterAsSingle(CreateBrainsFactory);
            container.RegisterAsSingle(CreateAIBrainsContext);

            container.RegisterAsSingle(CreateEnemiesFactory);
            container.RegisterAsSingle(CreateWavesFactory);

            container.RegisterAsSingle(CreateWaveProviderService);

            container.RegisterAsSingle(CreateExplosionService);
            container.RegisterAsSingle(CreateExplosionEffectsService).NonLazy();

            container.RegisterAsSingle(CreatePlacementService);

            container.RegisterAsSingle(CreateGameplayStatesFactory);
            container.RegisterAsSingle(CreateGameplayStatesContext);

            container.RegisterAsSingle(CreateGameplayUIRoot).NonLazy();

            container.RegisterAsSingle(CreateGameplayPresentersFactory);
            container.RegisterAsSingle(CreateGameplayPopupService);
            container.RegisterAsSingle(CreateGameplayScreenPresenter).NonLazy();
        }

        private static LevelConfig GetLevelConfig(
            DIContainer container,
            GameplayInputArgs args)
        {
            LevelsListConfig levelsListConfig = container
                .Resolve<ConfigsProviderService>()
                .GetConfig<LevelsListConfig>();

            LevelConfig levelConfig = levelsListConfig.GetBy(args.LevelNumber);

            return levelConfig;
        }

        private static DesktopInput CreateDesktopInput(DIContainer container)
        {
            return new DesktopInput();
        }

        private static GroundClickService CreateGroundClickService(
            DIContainer container)
        {
            return new GroundClickService(
                container.Resolve<IInputService>(),
                Camera.main);
        }

        private static EntitiesFactory CreateEntitiesFactory(
            DIContainer container)
        {
            return new EntitiesFactory(container);
        }

        private static EntitiesLifeContext CreateEntitiesLifeContext(
            DIContainer container)
        {
            return new EntitiesLifeContext();
        }

        private static CollidersRegistryService CreateCollidersRegistryService(
            DIContainer container)
        {
            return new CollidersRegistryService();
        }

        private static MonoEntitiesFactory CreateMonoEntitiesFactory(
            DIContainer container)
        {
            return new MonoEntitiesFactory(
                container.Resolve<ResourcesAssetsLoader>(),
                container.Resolve<EntitiesLifeContext>(),
                container.Resolve<CollidersRegistryService>());
        }

        private static BrainsFactory CreateBrainsFactory(
            DIContainer container)
        {
            return new BrainsFactory(container);
        }

        private static AIBrainsContext CreateAIBrainsContext(
            DIContainer container)
        {
            return new AIBrainsContext();
        }

        private static EnemiesFactory CreateEnemiesFactory(
            DIContainer container)
        {
            return new EnemiesFactory(container);
        }

        private static WavesFactory CreateWavesFactory(
            DIContainer container)
        {
            return new WavesFactory(container);
        }

        private static WaveProviderService CreateWaveProviderService(
            DIContainer container)
        {
            return new WaveProviderService(
                container.Resolve<LevelConfig>(),
                container.Resolve<WavesFactory>());
        }

        private static ExplosionService CreateExplosionService(
            DIContainer container)
        {
            return new ExplosionService(
                container.Resolve<CollidersRegistryService>());
        }

        private static ExplosionEffectsService CreateExplosionEffectsService(
            DIContainer container)
        {
            return new ExplosionEffectsService(
                container.Resolve<ExplosionService>());
        }

        private static PlacementService CreatePlacementService(
            DIContainer container)
        {
            return new PlacementService(
                container.Resolve<EntitiesFactory>(),
                container.Resolve<EntitiesLifeContext>(),
                container.Resolve<BrainsFactory>(),
                container.Resolve<WalletService>(),
                container.Resolve<LevelConfig>());
        }

        private static GameplayStatesFactory CreateGameplayStatesFactory(
            DIContainer container)
        {
            return new GameplayStatesFactory(container);
        }

        private static GameplayStatesContext CreateGameplayStatesContext(
            DIContainer container)
        {
            return new GameplayStatesContext(
                container.Resolve<GameplayStatesFactory>());
        }

        private static UIRoot CreateGameplayUIRoot(DIContainer container)
        {
            ResourcesAssetsLoader resourcesAssetsLoader =
                container.Resolve<ResourcesAssetsLoader>();

            UIRoot gameplayUIRootPrefab = resourcesAssetsLoader
                .Load<UIRoot>("UI/Gameplay/GameplayUIRoot");

            return Object.Instantiate(gameplayUIRootPrefab);
        }

        private static GameplayPresentersFactory CreateGameplayPresentersFactory(
            DIContainer container)
        {
            return new GameplayPresentersFactory(container);
        }

        private static GameplayPopupService CreateGameplayPopupService(
            DIContainer container)
        {
            return new GameplayPopupService(
                container.Resolve<ViewsFactory>(),
                container.Resolve<UIRoot>(),
                container.Resolve<GameplayPresentersFactory>());
        }

        private static GameplayScreenPresenter CreateGameplayScreenPresenter(
            DIContainer container)
        {
            UIRoot uiRoot = container.Resolve<UIRoot>();

            GameplayScreenView view = container
                .Resolve<ViewsFactory>()
                .Create<GameplayScreenView>(
                    ViewIDs.GameplayScreenView,
                    uiRoot.HUDLayer);

            GameplayScreenPresenter presenter = container
                .Resolve<GameplayPresentersFactory>()
                .CreateGameplayScreenPresenter(view);

            return presenter;
        }
    }
}