using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosion;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Mines;
using Assets._Project.Develop.Runtime.Gameplay.Features.Waves;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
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

        public GameplayStateMachine CreateCoreLoopState(Entity building)
        {
            LevelConfig levelConfig = _container.Resolve<LevelConfig>();

            WaveProviderService waveProviderService =
                _container.Resolve<WaveProviderService>();

            CombatState combatState = CreateCombatState(building);
            RestState restState = CreateRestState();

            RestTimeElapsedCondition restTimeElapsedCondition =
                new RestTimeElapsedCondition(restState, levelConfig.RestDuration);

            ICompositeCondition combatToRestCondition = new CompositeCondition()
                .Add(new FuncCondition(() =>
                    waveProviderService.CurrentWaveResult.Value == WaveResults.Completed))
                .Add(new FuncCondition(() => waveProviderService.HasNextWave()))
                .Add(new FuncCondition(() => building.IsDead.Value == false))
                .Add(new FuncCondition(() => building.CurrentHealth.Value > 0));

            ICompositeCondition restToCombatCondition = new CompositeCondition()
                .Add(restTimeElapsedCondition)
                .Add(new FuncCondition(() => waveProviderService.HasNextWave()))
                .Add(new FuncCondition(() => building.IsDead.Value == false))
                .Add(new FuncCondition(() => building.CurrentHealth.Value > 0));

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
                building);
        }

        private RestState CreateRestState()
        {
            return new RestState(
                _container.Resolve<GroundClickService>(),
                _container.Resolve<MinePlacementService>());
        }
    }
}