using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.UI.CommonViews;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.UI.Gameplay.HealthDisplay
{
    public class EntityHealthPresenter : IPresenter
    {
        private readonly Entity _entity;
        private readonly BarWithText _bar;

        private readonly List<IDisposable> _disposables = new();

        private ReactiveVariable<float> _health;
        private ReactiveVariable<float> _maxHealth;

        public EntityHealthPresenter(Entity entity, BarWithText bar)
        {
            _entity = entity;
            _bar = bar;
        }

        public BarWithText Bar => _bar;

        public void Initialize()
        {
            _health = _entity.CurrentHealth;
            _maxHealth = _entity.MaxHealth;

            _disposables.Add(_health.Subscribe(OnHealthChanged));
            _disposables.Add(_maxHealth.Subscribe(OnMaxHealthChanged));

            UpdateHealth();
        }

        public void Dispose()
        {
            foreach (IDisposable disposable in _disposables)
                disposable.Dispose();

            _disposables.Clear();
        }

        private void OnHealthChanged(float oldValue, float newValue) => UpdateHealth();

        private void OnMaxHealthChanged(float oldValue, float newValue) => UpdateHealth();

        private void UpdateHealth()
        {
            _bar.UpdateText($"{_health.Value:0} / {_maxHealth.Value:0}");
            _bar.UpdateSlider(_health.Value / _maxHealth.Value);
        }
    }
}