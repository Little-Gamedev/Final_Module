using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class MoveToTargetState : State, IUpdatableState
    {
        private readonly Transform _transform;
        private readonly Transform _target;

        private readonly ReactiveVariable<Vector3> _moveDirection;

        public MoveToTargetState(Entity entity, Entity target)
        {
            _transform = entity.Transform;
            _target = target.Transform;

            _moveDirection = entity.MoveDirection;
        }

        public override void Enter()
        {
            base.Enter();

            UpdateMoveDirection();
        }

        public override void Exit()
        {
            base.Exit();

            _moveDirection.Value = Vector3.zero;
        }

        public void Update(float deltaTime)
        {
            UpdateMoveDirection();
        }

        private void UpdateMoveDirection()
        {
            Vector3 direction = _target.position - _transform.position;

            direction.y = 0;

            _moveDirection.Value = direction.normalized;
        }
    }
}