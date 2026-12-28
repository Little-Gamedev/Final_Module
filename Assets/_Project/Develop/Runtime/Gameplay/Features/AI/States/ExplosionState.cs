using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class ExplosionState : State, IUpdatableState
    {
        private readonly ReactiveVariable<float> _explosionDamage;
        private readonly ReactiveVariable<bool> _hasExploded;
        private readonly ReactiveEvent<float> _targetTakeDamageRequest;

        public ExplosionState(Entity entity, Entity target)
        {
            _explosionDamage = entity.ExplosionDamage;
            _hasExploded = entity.HasExploded;
            _targetTakeDamageRequest = target.TakeDamageRequest;
        }

        public override void Enter()
        {
            base.Enter();

            _hasExploded.Value = true;

            _targetTakeDamageRequest.Invoke(_explosionDamage.Value);
        }

        public void Update(float deltaTime)
        {
        }
    }
}