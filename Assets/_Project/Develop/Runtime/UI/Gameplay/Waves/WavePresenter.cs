using Assets._Project.Develop.Runtime.Gameplay.Features.Waves;
using Assets._Project.Develop.Runtime.UI.CommonViews;
using Assets._Project.Develop.Runtime.UI.Core;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.Waves
{
    public class WavePresenter : IPresenter
    {
        private readonly IconTextView _view;
        private readonly WaveProviderService _waveProviderService;

        private IDisposable _currentWaveNumberChangedDisposable;

        public WavePresenter(
            IconTextView view,
            WaveProviderService waveProviderService)
        {
            _view = view;
            _waveProviderService = waveProviderService;
        }

        public void Initialize()
        {
            _currentWaveNumberChangedDisposable = _waveProviderService
                .CurrentWaveNumber
                .Subscribe(OnCurrentWaveNumberChanged);

            UpdateWaveNumber();
        }

        public void Dispose()
        {
            _currentWaveNumberChangedDisposable.Dispose();
        }

        private void OnCurrentWaveNumberChanged(int oldValue, int newValue) => UpdateWaveNumber();

        private void UpdateWaveNumber()
        {
            _view.SetText($"{_waveProviderService.CurrentWaveNumber.Value} / {_waveProviderService.WavesCount}");
        }
    }
}