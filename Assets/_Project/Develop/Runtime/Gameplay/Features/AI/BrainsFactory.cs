using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI.States;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI
{
    public class BrainsFactory
    {
        private readonly AIBrainsContext _brainsContext;

        public BrainsFactory(DIContainer container)
        {
            _brainsContext = container.Resolve<AIBrainsContext>();
        }

        public StateMachineBrain CreateEnemyBrain(
            Entity entity,
            Entity target,
            float explosionDistance)
        {
            AIStateMachine stateMachine = CreateEnemyStateMachine(
                entity,
                target,
                explosionDistance);

            StateMachineBrain brain = new StateMachineBrain(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        private AIStateMachine CreateEnemyStateMachine(
            Entity entity,
            Entity target,
            float explosionDistance)
        {
            MoveToTargetState moveToTargetState = new MoveToTargetState(entity, target);

            ExplosionState explosionState = new ExplosionState(entity, target);

            ICompositeCondition canExplode = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false))
                .Add(new FuncCondition(() => entity.CurrentHealth.Value > 0))
                .Add(new FuncCondition(() => entity.HasExploded.Value == false))
                .Add(new FuncCondition(() => target.IsDead.Value == false))
                .Add(new FuncCondition(() => target.CurrentHealth.Value > 0))
                .Add(new FuncCondition(() => Vector3.Distance(
                    entity.Transform.position,
                    target.Transform.position) <= explosionDistance));

            AIStateMachine stateMachine = new AIStateMachine();

            stateMachine.AddState(moveToTargetState);
            stateMachine.AddState(explosionState);

            stateMachine.AddTransition(
                moveToTargetState,
                explosionState,
                canExplode);

            return stateMachine;
        }
    }
}