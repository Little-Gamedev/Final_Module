using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Shoot
{
    public class InstantShootSystem :
        IInitializableSystem,
        IDisposableSystem
    {
        private readonly EntitiesFactory _entitiesFactory;

        private Transform _shootPoint;

        private ReactiveVariable<float> _damage;
        private ReactiveVariable<bool> _inAttackCooldown;
        private ReactiveVariable<bool> _isDead;

        private ReactiveEvent<Entity> _shootRequest;
        private ReactiveEvent _shootEvent;

        private float _projectileSpeed;

        private IDisposable _shootRequestDisposable;

        public InstantShootSystem(EntitiesFactory entitiesFactory)
        {
            _entitiesFactory = entitiesFactory;
        }

        public void OnInit(Entity entity)
        {
            _shootPoint = entity.ShootPoint;

            _damage = entity.InstantAttackDamage;
            _projectileSpeed = entity.ProjectileSpeed;

            _inAttackCooldown = entity.InAttackCooldown;
            _isDead = entity.IsDead;

            _shootRequest = entity.ShootRequest;
            _shootEvent = entity.ShootEvent;

            _shootRequestDisposable = _shootRequest.Subscribe(OnShootRequest);
        }

        public void OnDispose()
        {
            _shootRequestDisposable.Dispose();
        }

        private void OnShootRequest(Entity target)
        {
            if (_isDead.Value || _inAttackCooldown.Value)
                return;

            if (target == null || target.IsInit == false)
                return;

            if (target.IsDead.Value || target.CurrentHealth.Value <= 0)
                return;

            _entitiesFactory.CreateProjectile(
                _shootPoint.position,
                target,
                _damage.Value,
                _projectileSpeed);

            _shootEvent.Invoke();
        }
    }
}