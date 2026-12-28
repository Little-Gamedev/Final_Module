using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Waves;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Infrastructure.DI;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Waves
{
    public class WavesFactory
    {
        private readonly DIContainer _container;

        public WavesFactory(DIContainer container)
        {
            _container = container;
        }

        public Wave Create(WaveConfig config, Entity building)
        {
            return new Wave(
                config,
                _container.Resolve<LevelConfig>().EnemyConfig,
                _container.Resolve<EnemiesFactory>(),
                _container.Resolve<EntitiesLifeContext>(),
                building);
        }
    }
}