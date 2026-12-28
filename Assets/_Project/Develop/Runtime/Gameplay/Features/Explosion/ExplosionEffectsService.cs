using Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Explosion
{
    public class ExplosionEffectsService : IInitializable, IDisposable
    {
        private const float EffectHeightOffset = 0.1f;

        private readonly ExplosionService _explosionService;

        public ExplosionEffectsService(ExplosionService explosionService)
        {
            _explosionService = explosionService;
        }

        public void Initialize()
        {
            _explosionService.Exploded += OnExploded;
        }

        public void Dispose()
        {
            _explosionService.Exploded -= OnExploded;
        }

        private void OnExploded(Vector3 position, ExplosionConfig config)
        {
            if (config.EffectPrefab == null)
                return;

            Vector3 effectPosition = position + Vector3.up * EffectHeightOffset;

            Object.Instantiate(
                config.EffectPrefab,
                effectPosition,
                Quaternion.identity);
        }
    }
}