using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI.States;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.Conditions;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI
{
    public class BrainsFactory
    {
        private const float AttackAngleTolerance = 3f;

        private readonly AIBrainsContext _brainsContext;
        private readonly EntitiesLifeContext _entitiesLifeContext;

        public BrainsFactory(DIContainer container)
        {
            _brainsContext = container.Resolve<AIBrainsContext>();
            _entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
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

        public StateMachineBrain CreateShooterEnemyBrain(
            Entity entity,
            Entity target,
            float attackDistance)
        {
            AIStateMachine stateMachine = CreateShooterEnemyStateMachine(
                entity,
                target,
                attackDistance);

            StateMachineBrain brain = new StateMachineBrain(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        public StateMachineBrain CreateTurretBrain(Entity entity)
        {
            ITargetSelector targetSelector =
                new NearestEnemyTargetSelector(entity);

            FindTargetState findTargetState = new FindTargetState(
                targetSelector,
                _entitiesLifeContext,
                entity);

            AIStateMachine combatStateMachine =
                CreateTurretCombatStateMachine(entity);

            AIParallelState parallelState = new AIParallelState(
                findTargetState,
                combatStateMachine);

            AIStateMachine stateMachine = new AIStateMachine();

            stateMachine.AddState(parallelState);

            StateMachineBrain brain = new StateMachineBrain(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        private AIStateMachine CreateEnemyStateMachine(
            Entity entity,
            Entity target,
            float explosionDistance)
        {
            MoveToTargetState moveToTargetState =
                new MoveToTargetState(entity, target);

            ExplosionState explosionState =
                new ExplosionState(entity, target);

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

        private AIStateMachine CreateShooterEnemyStateMachine(
            Entity entity,
            Entity target,
            float attackDistance)
        {
            MoveToTargetState moveToTargetState =
                new MoveToTargetState(entity, target);

            RotateToTargetState rotateToTargetState =
                new RotateToTargetState(entity);

            ShootTriggerState shootTriggerState =
                new ShootTriggerState(entity);

            ICompositeCondition reachedAttackDistance = new CompositeCondition()
                .Add(new FuncCondition(() => IsAlive(entity)))
                .Add(new FuncCondition(() => IsAlive(target)))
                .Add(new FuncCondition(() =>
                    IsTargetInRange(entity, target, attackDistance)));

            ICompositeCondition canShoot = new CompositeCondition()
                .Add(new FuncCondition(() => IsAlive(entity)))
                .Add(new FuncCondition(() => IsAlive(target)))
                .Add(new FuncCondition(() =>
                    entity.InAttackCooldown.Value == false))
                .Add(new FuncCondition(() =>
                    IsTargetInRange(entity, target, attackDistance)))
                .Add(new FuncCondition(() =>
                    IsLookingAtTarget(entity, target)));

            ICondition cooldownCompleted = new FuncCondition(() =>
                entity.InAttackCooldown.Value == false);

            AIStateMachine stateMachine = new AIStateMachine();

            stateMachine.AddState(moveToTargetState);
            stateMachine.AddState(rotateToTargetState);
            stateMachine.AddState(shootTriggerState);

            stateMachine.AddTransition(
                moveToTargetState,
                rotateToTargetState,
                reachedAttackDistance);

            stateMachine.AddTransition(
                rotateToTargetState,
                shootTriggerState,
                canShoot);

            stateMachine.AddTransition(
                shootTriggerState,
                rotateToTargetState,
                cooldownCompleted);

            return stateMachine;
        }

        private AIStateMachine CreateTurretCombatStateMachine(Entity entity)
        {
            RotateToTargetState rotateToTargetState =
                new RotateToTargetState(entity);

            ShootTriggerState shootTriggerState =
                new ShootTriggerState(entity);

            ICompositeCondition canShoot = new CompositeCondition()
                .Add(new FuncCondition(() =>
                    entity.IsDead.Value == false))
                .Add(new FuncCondition(() =>
                    IsAlive(entity.CurrentTarget.Value)))
                .Add(new FuncCondition(() =>
                    entity.InAttackCooldown.Value == false))
                .Add(new FuncCondition(() =>
                    IsLookingAtTarget(entity, entity.CurrentTarget.Value)));

            ICondition returnToRotation = new FuncCondition(() => true);

            AIStateMachine stateMachine = new AIStateMachine();

            stateMachine.AddState(rotateToTargetState);
            stateMachine.AddState(shootTriggerState);

            stateMachine.AddTransition(
                rotateToTargetState,
                shootTriggerState,
                canShoot);

            stateMachine.AddTransition(
                shootTriggerState,
                rotateToTargetState,
                returnToRotation);

            return stateMachine;
        }

        private bool IsAlive(Entity entity)
        {
            return entity != null
                && entity.IsInit
                && entity.IsDead.Value == false
                && entity.CurrentHealth.Value > 0;
        }

        private bool IsTargetInRange(
            Entity entity,
            Entity target,
            float attackDistance)
        {
            if (target == null || target.IsInit == false)
                return false;

            Vector3 direction = target.Transform.position - entity.Transform.position;

            direction.y = 0;

            return direction.magnitude <= attackDistance;
        }

        private bool IsLookingAtTarget(Entity entity, Entity target)
        {
            if (target == null || target.IsInit == false)
                return false;

            Vector3 direction = target.Transform.position - entity.Transform.position;

            direction.y = 0;

            if (direction == Vector3.zero)
                return true;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            float angleToTarget = Quaternion.Angle(
                entity.Transform.rotation,
                targetRotation);

            return angleToTarget < AttackAngleTolerance;
        }
    }
}