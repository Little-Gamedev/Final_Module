using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class ShootTriggerState : State, IUpdatableState
    {
        private readonly ReactiveVariable<Entity> _currentTarget;
        private readonly ReactiveEvent<Entity> _shootRequest;

        public ShootTriggerState(Entity entity)
        {
            _currentTarget = entity.CurrentTarget;
            _shootRequest = entity.ShootRequest;
        }

        public override void Enter()
        {
            base.Enter();

            _shootRequest.Invoke(_currentTarget.Value);
        }

        public void Update(float deltaTime)
        {
        }
    }
}