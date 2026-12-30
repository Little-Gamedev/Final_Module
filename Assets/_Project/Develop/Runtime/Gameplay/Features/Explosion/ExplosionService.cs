using Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Explosion
{
    public class ExplosionService
    {
        private const int InitialBufferSize = 16;

        public event Action<Vector3, ExplosionConfig> Exploded;

        private readonly CollidersRegistryService _collidersRegistryService;

        private readonly Buffer<Collider> _collidersBuffer = new(InitialBufferSize);
        private readonly HashSet<Entity> _damagedEntities = new();

        public ExplosionService(CollidersRegistryService collidersRegistryService)
        {
            _collidersRegistryService = collidersRegistryService;
        }

        public void Explode(Vector3 position, ExplosionConfig config)
        {
            Explode(position, config, config.Damage);
        }

        public void Explode(
            Vector3 position,
            ExplosionConfig config,
            float damage)
        {
            FindColliders(position, config.Radius);

            ApplyDamage(damage);

            Exploded?.Invoke(position, config);
        }

        private void FindColliders(Vector3 position, float radius)
        {
            while (true)
            {
                _collidersBuffer.Count = Physics.OverlapSphereNonAlloc(
                    position,
                    radius,
                    _collidersBuffer.Items,
                    Layers.CharactersMask,
                    QueryTriggerInteraction.Ignore);

                if (_collidersBuffer.Count < _collidersBuffer.Items.Length)
                    return;

                _collidersBuffer.Items =
                    new Collider[_collidersBuffer.Items.Length * 2];
            }
        }

        private void ApplyDamage(float damage)
        {
            _damagedEntities.Clear();

            for (int i = 0; i < _collidersBuffer.Count; i++)
            {
                Collider collider = _collidersBuffer.Items[i];

                Entity entity = _collidersRegistryService.GetBy(collider);

                if (entity == null || entity.IsInit == false)
                    continue;

                if (entity.IsDead.Value || entity.CurrentHealth.Value <= 0)
                    continue;

                if (_damagedEntities.Add(entity) == false)
                    continue;

                entity.TakeDamageRequest.Invoke(damage);
            }
        }
    }
}