using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using Assets._Project.Develop.Runtime.Gameplay.Features.MovementFeature;
using Assets._Project.Develop.Runtime.Gameplay.Features.Waves;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.ToxicPuddles
{
    public class ToxicPuddleDamageSystem :
        IInitializableSystem,
        IUpdatableSystem
    {
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly WaveProviderService _waveProviderService;

        private Transform _transform;

        private float _radius;
        private float _damage;
        private float _damageInterval;

        private int _waveNumber;

        private ReactiveVariable<float> _currentTime;

        public ToxicPuddleDamageSystem(
            EntitiesLifeContext entitiesLifeContext,
            WaveProviderService waveProviderService)
        {
            _entitiesLifeContext = entitiesLifeContext;
            _waveProviderService = waveProviderService;
        }

        public void OnInit(Entity entity)
        {
            _transform = entity.Transform;

            _radius = entity.ToxicPuddleRadius;
            _damage = entity.ToxicPuddleDamage;
            _damageInterval = entity.ToxicPuddleDamageInterval;

            _waveNumber = entity.ToxicPuddleWaveNumber;

            _currentTime = entity.ToxicPuddleDamageCurrentTime;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_waveProviderService.InProcess == false)
                return;

            if (_waveProviderService.CurrentWaveNumber.Value != _waveNumber)
                return;

            _currentTime.Value += deltaTime;

            while (_currentTime.Value >= _damageInterval)
            {
                _currentTime.Value -= _damageInterval;

                ApplyDamage();
            }
        }

        private void ApplyDamage()
        {
            IReadOnlyList<Entity> entities = _entitiesLifeContext.Entities;

            for (int i = 0; i < entities.Count; i++)
            {
                Entity target = entities[i];

                if (IsAvailable(target) == false)
                    continue;

                if (IsInRadius(target) == false)
                    continue;

                target.TakeDamageRequest.Invoke(_damage);
            }
        }

        private bool IsAvailable(Entity target)
        {
            if (target.IsInit == false)
                return false;

            if (target.HasComponent<MoveDirection>() == false)
                return false;

            if (target.HasComponent<TakeDamageRequest>() == false)
                return false;

            if (target.TryGetIsDead(out ReactiveVariable<bool> isDead)
                && isDead.Value)
                return false;

            if (target.TryGetCurrentHealth(out ReactiveVariable<float> health)
                && health.Value <= 0)
                return false;

            if (target.TryGetHasExploded(out ReactiveVariable<bool> hasExploded)
                && hasExploded.Value)
                return false;

            return true;
        }

        private bool IsInRadius(Entity target)
        {
            Vector3 direction =
                target.Transform.position - _transform.position;

            direction.y = 0;

            return direction.sqrMagnitude <= _radius * _radius;
        }
    }
}