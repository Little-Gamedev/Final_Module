using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Gameplay.States;
using Assets._Project.Develop.Runtime.UI.CommonViews;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.Waves
{
    public class RestTimerPresenter : IPresenter
    {
        private readonly TextView _view;
        private readonly GameplayStatesContext _gameplayStatesContext;
        private readonly MineConfig _mineConfig;
        private readonly IReadOnlyVariable<int> _gold;

        private IDisposable _remainingRestSecondsChangedDisposable;
        private IDisposable _goldChangedDisposable;

        public RestTimerPresenter(
            TextView view,
            GameplayStatesContext gameplayStatesContext,
            MineConfig mineConfig,
            IReadOnlyVariable<int> gold)
        {
            _view = view;
            _gameplayStatesContext = gameplayStatesContext;
            _mineConfig = mineConfig;
            _gold = gold;
        }

        public void Initialize()
        {
            _remainingRestSecondsChangedDisposable = _gameplayStatesContext
                .RemainingRestSeconds
                .Subscribe(OnRemainingRestSecondsChanged);

            _goldChangedDisposable = _gold.Subscribe(OnGoldChanged);

            UpdateView();
        }

        public void Dispose()
        {
            _remainingRestSecondsChangedDisposable?.Dispose();
            _goldChangedDisposable?.Dispose();
        }

        private void OnRemainingRestSecondsChanged(int oldValue, int newValue)
        {
            UpdateView();
        }

        private void OnGoldChanged(int oldValue, int newValue)
        {
            UpdateView();
        }

        private void UpdateView()
        {
            int remainingSeconds = _gameplayStatesContext.RemainingRestSeconds.Value;

            if (remainingSeconds <= 0)
            {
                _view.gameObject.SetActive(false);
                return;
            }

            string mineHint = GetMineHint();

            _view.SetText($"До следующей волны: {remainingSeconds} сек.\n{mineHint}");

            _view.gameObject.SetActive(true);
        }

        private string GetMineHint()
        {
            if (_gold.Value < _mineConfig.Price)
                return $"Недостаточно золота. Цена мины — {_mineConfig.Price}";

            return $"ЛКМ — установить мину за {_mineConfig.Price} золота";
        }
    }
}