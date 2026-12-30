using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Cooldown
{
    public class AttackCooldownTimerSystem :
        IInitializableSystem,
        IUpdatableSystem,
        IDisposableSystem
    {
        private ReactiveVariable<float> _initialTime;
        private ReactiveVariable<float> _currentTime;
        private ReactiveVariable<bool> _inAttackCooldown;

        private ReactiveEvent _shootEvent;

        private IDisposable _shootDisposable;

        public void OnInit(Entity entity)
        {
            _initialTime = entity.AttackCooldownInitialTime;
            _currentTime = entity.AttackCooldownCurrentTime;
            _inAttackCooldown = entity.InAttackCooldown;

            _shootEvent = entity.ShootEvent;

            _shootDisposable = _shootEvent.Subscribe(OnShoot);
        }

        public void OnUpdate(float deltaTime)
        {
            if (_inAttackCooldown.Value == false)
                return;

            _currentTime.Value -= deltaTime;

            if (CooldownIsOver())
            {
                _currentTime.Value = 0;
                _inAttackCooldown.Value = false;
            }
        }

        public void OnDispose()
        {
            _shootDisposable.Dispose();
        }

        private void OnShoot()
        {
            _currentTime.Value = _initialTime.Value;
            _inAttackCooldown.Value = true;
        }

        private bool CooldownIsOver() => _currentTime.Value <= 0;
    }
}