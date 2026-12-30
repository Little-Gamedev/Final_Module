using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class RotateToTargetState : State, IUpdatableState
    {
        private readonly Transform _transform;

        private readonly ReactiveVariable<Entity> _currentTarget;
        private readonly ReactiveVariable<Vector3> _rotationDirection;

        public RotateToTargetState(Entity entity)
        {
            _transform = entity.Transform;

            _currentTarget = entity.CurrentTarget;
            _rotationDirection = entity.RotationDirection;
        }

        public void Update(float deltaTime)
        {
            Entity target = _currentTarget.Value;

            if (target == null || target.IsInit == false)
            {
                _rotationDirection.Value = Vector3.zero;

                return;
            }

            Vector3 direction = target.Transform.position - _transform.position;

            direction.y = 0;

            _rotationDirection.Value = direction.normalized;
        }

        public override void Exit()
        {
            base.Exit();

            _rotationDirection.Value = Vector3.zero;
        }
    }
}