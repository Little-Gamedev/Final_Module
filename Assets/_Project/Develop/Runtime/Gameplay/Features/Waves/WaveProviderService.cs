using Assets._Project.Develop.Runtime.Configs.Gameplay.Levels;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Waves;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Waves
{
    public class WaveProviderService : IDisposable
    {
        private readonly ReactiveVariable<int> _currentWaveNumber = new();

        private readonly ReactiveVariable<WaveResults> _currentWaveResult =
            new(WaveResults.Uncompleted);

        private readonly LevelConfig _levelConfig;
        private readonly WavesFactory _wavesFactory;

        private Wave _currentWave;

        private IDisposable _waveCompletedDisposable;

        public WaveProviderService(
            LevelConfig levelConfig,
            WavesFactory wavesFactory)
        {
            _levelConfig = levelConfig;
            _wavesFactory = wavesFactory;
        }

        public IReadOnlyVariable<int> CurrentWaveNumber => _currentWaveNumber;

        public IReadOnlyVariable<WaveResults> CurrentWaveResult => _currentWaveResult;

        public int WavesCount => _levelConfig.WaveConfigs.Count;

        public bool InProcess => _currentWave != null && _currentWave.InProcess;

        public bool HasNextWave() => _currentWaveNumber.Value < WavesCount;

        public void SwitchToNext(Entity building)
        {
            if (HasNextWave() == false)
                throw new InvalidOperationException("Следующей волны не существует");

            if (_currentWave != null)
                CleanupCurrent();

            WaveConfig waveConfig =
                _levelConfig.WaveConfigs[_currentWaveNumber.Value];

            _currentWave = _wavesFactory.Create(waveConfig, building);

            _currentWaveResult.Value = WaveResults.Uncompleted;
            _currentWaveNumber.Value++;
        }

        public void StartCurrent(Action<Entity, int> onEnemySpawned = null)
        {
            if (_currentWave == null)
                throw new InvalidOperationException("Волна не выбрана");

            if (_currentWave.InProcess || _waveCompletedDisposable != null)
                throw new InvalidOperationException("Волна уже была запущена");

            _waveCompletedDisposable =
                _currentWave.Completed.Subscribe(OnWaveCompleted);

            _currentWave.Start(onEnemySpawned);
        }

        public void UpdateCurrent(float deltaTime)
        {
            _currentWave?.Update(deltaTime);
        }

        public void CleanupCurrent()
        {
            _waveCompletedDisposable?.Dispose();
            _waveCompletedDisposable = null;

            _currentWave?.Cleanup();
            _currentWave = null;
        }

        public void Dispose()
        {
            _waveCompletedDisposable?.Dispose();
            _waveCompletedDisposable = null;

            _currentWave?.Dispose();
            _currentWave = null;
        }

        private void OnWaveCompleted()
        {
            _currentWaveResult.Value = WaveResults.Completed;
        }
    }
}