using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.Waves;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Attack.Projectile
{
    public class ProjectileFlightSystem :
        IInitializableSystem,
        IUpdatableSystem
    {
        private const float HitDistance = 0.5f;

        private readonly WaveProviderService _waveProviderService;

        private Transform _transform;

        private ReactiveVariable<Entity> _currentTarget;
        private ReactiveVariable<Vector3> _moveDirection;
        private ReactiveVariable<float> _damage;
        private ReactiveVariable<bool> _isDead;

        private Vector3 _previousDirection;
        private bool _hasPreviousDirection;

        public ProjectileFlightSystem(WaveProviderService waveProviderService)
        {
            _waveProviderService = waveProviderService;
        }

        public void OnInit(Entity entity)
        {
            _transform = entity.Transform;

            _currentTarget = entity.CurrentTarget;
            _moveDirection = entity.MoveDirection;
            _damage = entity.InstantAttackDamage;
            _isDead = entity.IsDead;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isDead.Value)
                return;

            Entity target = _currentTarget.Value;

            if (_waveProviderService.InProcess == false ||
                IsTargetAvailable(target) == false)
            {
                FinishFlight();

                return;
            }

            Vector3 direction = target.Transform.position - _transform.position;

            direction.y = 0;

            if (HasReachedTarget(direction))
            {
                FinishFlight();

                target.TakeDamageRequest.Invoke(_damage.Value);

                return;
            }

            _previousDirection = direction;
            _hasPreviousDirection = true;

            _moveDirection.Value = direction.normalized;
        }

        private bool IsTargetAvailable(Entity target)
        {
            return target != null
                && target.IsInit
                && target.IsDead.Value == false
                && target.CurrentHealth.Value > 0;
        }

        private bool HasReachedTarget(Vector3 direction)
        {
            if (direction.magnitude <= HitDistance)
                return true;

            if (_hasPreviousDirection == false)
                return false;

            Vector3 difference = direction - _previousDirection;

            if (difference.sqrMagnitude == 0)
                return false;

            float progress = Mathf.Clamp01(
                -Vector3.Dot(_previousDirection, difference)
                / difference.sqrMagnitude);

            Vector3 nearestDirection =
                _previousDirection + difference * progress;

            return nearestDirection.magnitude <= HitDistance;
        }

        private void FinishFlight()
        {
            _moveDirection.Value = Vector3.zero;
            _isDead.Value = true;
        }
    }
}