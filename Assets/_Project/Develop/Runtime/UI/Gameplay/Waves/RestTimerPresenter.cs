using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.UI.CommonViews;
using Assets._Project.Develop.Runtime.UI.Core;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.Waves
{
    public class RestTimerPresenter : IPresenter
    {
        private readonly TextView _view;
        private readonly GameplayStatesContext _gameplayStatesContext;

        private IDisposable _remainingRestSecondsChangedDisposable;

        public RestTimerPresenter(
            TextView view,
            GameplayStatesContext gameplayStatesContext)
        {
            _view = view;
            _gameplayStatesContext = gameplayStatesContext;
        }

        public void Initialize()
        {
            _remainingRestSecondsChangedDisposable = _gameplayStatesContext
                .RemainingRestSeconds
                .Subscribe(OnRemainingRestSecondsChanged);

            UpdateView();
        }

        public void Dispose()
        {
            _remainingRestSecondsChangedDisposable?.Dispose();
        }

        private void OnRemainingRestSecondsChanged(
            int oldValue,
            int newValue)
        {
            UpdateView();
        }

        private void UpdateView()
        {
            int remainingSeconds =
                _gameplayStatesContext.RemainingRestSeconds.Value;

            if (remainingSeconds <= 0)
            {
                _view.gameObject.SetActive(false);

                return;
            }

            _view.SetText($"До следующей волны: {remainingSeconds} сек.");

            _view.gameObject.SetActive(true);
        }
    }
}