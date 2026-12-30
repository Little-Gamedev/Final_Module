using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Meta.PermanentAbilities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosion;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.PermanentAbilities;
using Assets._Project.Develop.Runtime.Gameplay.Features.Placement;
using Assets._Project.Develop.Runtime.Gameplay.Features.Waves;
using Assets._Project.Develop.Runtime.Gameplay.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.GameStats;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentAbilities;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagement;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Gameplay.States
{
    public class GameplayStatesFactory
    {
        private readonly DIContainer _container;

        public GameplayStatesFactory(DIContainer container)
        {
            _container = container;
        }

        public GameplayStateMachine CreateGameplayStateMachine(
            Entity building,
            out RestTimeElapsedCondition restTimeElapsedCondition)
        {
            WaveProviderService waveProviderService =
                _container.Resolve<WaveProviderService>();

            GameplayStateMachine coreLoopState = CreateCoreLoopState(
                building,
                out restTimeElapsedCondition);

            DefeatState defeatState = CreateDefeatState();
            WinState winState = CreateWinState();

            FuncCondition buildingDestroyedCondition = new FuncCondition(() =>
                building.IsDead.Value || building.CurrentHealth.Value <= 0);

            ICompositeCondition coreLoopToWinStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() =>
                    waveProviderService.CurrentWaveNumber.Value > 0))
                .Add(new FuncCondition(() =>
                    waveProviderService.CurrentWaveResult.Value == WaveResults.Completed))
                .Add(new FuncCondition(() =>
                    waveProviderService.HasNextWave() == false))
                .Add(new FuncCondition(() =>
                    buildingDestroyedCondition.Evaluate() == false));

            GameplayStateMachine gameplayCycle = new GameplayStateMachine();

            gameplayCycle.AddState(coreLoopState);
            gameplayCycle.AddState(defeatState);
            gameplayCycle.AddState(winState);

            gameplayCycle.AddTransition(
                coreLoopState,
                defeatState,
                buildingDestroyedCondition);

            gameplayCycle.AddTransition(
                coreLoopState,
                winState,
                coreLoopToWinStateCondition);

            return gameplayCycle;
        }

        private GameplayStateMachine CreateCoreLoopState(
            Entity building,
            out RestTimeElapsedCondition restTimeElapsedCondition)
        {
            LevelConfig levelConfig = _container.Resolve<LevelConfig>();

            WaveProviderService waveProviderService =
                _container.Resolve<WaveProviderService>();

            CombatState combatState = CreateCombatState(building);
            RestState restState = CreateRestState();

            restTimeElapsedCondition =
                new RestTimeElapsedCondition(restState, levelConfig.RestDuration);

            ICompositeCondition combatToRestCondition = new CompositeCondition()
                .Add(new FuncCondition(() =>
                    waveProviderService.CurrentWaveResult.Value == WaveResults.Completed))
                .Add(new FuncCondition(() =>
                    waveProviderService.HasNextWave()))
                .Add(new FuncCondition(() =>
                    building.IsDead.Value == false))
                .Add(new FuncCondition(() =>
                    building.CurrentHealth.Value > 0));

            ICompositeCondition restToCombatCondition = new CompositeCondition()
                .Add(restTimeElapsedCondition)
                .Add(new FuncCondition(() =>
                    waveProviderService.HasNextWave()))
                .Add(new FuncCondition(() =>
                    building.IsDead.Value == false))
                .Add(new FuncCondition(() =>
                    building.CurrentHealth.Value > 0));

            List<IDisposable> disposables = new()
            {
                restTimeElapsedCondition
            };

            GameplayStateMachine coreLoopState = new GameplayStateMachine(disposables);

            coreLoopState.AddState(combatState);
            coreLoopState.AddState(restState);

            coreLoopState.AddTransition(
                combatState,
                restState,
                combatToRestCondition);

            coreLoopState.AddTransition(
                restState,
                combatState,
                restToCombatCondition);

            return coreLoopState;
        }

        private CombatState CreateCombatState(Entity building)
        {
            return new CombatState(
                _container.Resolve<WaveProviderService>(),
                _container.Resolve<GroundClickService>(),
                _container.Resolve<ExplosionService>(),
                _container.Resolve<LevelConfig>().PlayerExplosionConfig,
                CreateRunAbilities(),
                building);
        }

        private RunAbilities CreateRunAbilities()
        {
            PermanentAbilitiesService permanentAbilitiesService =
                _container.Resolve<PermanentAbilitiesService>();

            PermanentAbilitiesConfig config = _container
                .Resolve<ConfigsProviderService>()
                .GetConfig<PermanentAbilitiesConfig>();

            return new RunAbilities(
                permanentAbilitiesService,
                config);
        }

        private RestState CreateRestState()
        {
            return new RestState(
                _container.Resolve<GroundClickService>(),
                _container.Resolve<PlacementService>());
        }

        private WinState CreateWinState()
        {
            LevelConfig levelConfig = _container.Resolve<LevelConfig>();

            return new WinState(
                _container.Resolve<IInputService>(),
                _container.Resolve<GameStatsService>(),
                _container.Resolve<WalletService>(),
                levelConfig.VictoryGoldReward,
                levelConfig.VictoryDiamondReward,
                _container.Resolve<PlayerDataProvider>(),
                _container.Resolve<SceneSwitcherService>(),
                _container.Resolve<ICoroutinesPerformer>(),
                _container.Resolve<GameplayPopupService>());
        }

        private DefeatState CreateDefeatState()
        {
            return new DefeatState(
                _container.Resolve<IInputService>(),
                _container.Resolve<GameStatsService>(),
                _container.Resolve<PlayerDataProvider>(),
                _container.Resolve<SceneSwitcherService>(),
                _container.Resolve<ICoroutinesPerformer>(),
                _container.Resolve<GameplayPopupService>(),
                _container.Resolve<GameplayInputArgs>());
        }
    }
}