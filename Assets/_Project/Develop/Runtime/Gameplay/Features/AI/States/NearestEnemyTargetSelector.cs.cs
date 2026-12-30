using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class NearestEnemyTargetSelector : ITargetSelector
    {
        private readonly Transform _sourceTransform;

        public NearestEnemyTargetSelector(Entity entity)
        {
            _sourceTransform = entity.Transform;
        }

        public Entity SelectTargetFrom(IEnumerable<Entity> targets)
        {
            Entity nearestTarget = null;

            float minDistance = float.MaxValue;

            foreach (Entity target in targets)
            {
                if (IsAvailable(target) == false)
                    continue;

                float distance = GetDistanceTo(target);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestTarget = target;
                }
            }

            return nearestTarget;
        }

        private bool IsAvailable(Entity target)
        {
            if (target.IsInit == false)
                return false;

            if (target.HasComponent<IsEnemy>() == false)
                return false;

            if (target.IsDead.Value)
                return false;

            if (target.CurrentHealth.Value <= 0)
                return false;

            return target.CanApplyDamage.Evaluate();
        }

        private float GetDistanceTo(Entity target)
        {
            Vector3 direction =
                target.Transform.position - _sourceTransform.position;

            direction.y = 0;

            return direction.magnitude;
        }
    }
}