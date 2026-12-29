using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Explosion
{
    public class EnemyExplosionView : EntityView
    {
        [SerializeField] private ParticleSystem _explosionEffectPrefab;
        [SerializeField] private Transform _effectSpawnPoint;

        private IReadOnlyVariable<bool> _hasExploded;
        private IDisposable _hasExplodedChangedDisposable;

        protected override void OnEntityStartedWork(Entity entity)
        {
            _hasExploded = entity.HasExploded;

            _hasExplodedChangedDisposable = _hasExploded.Subscribe(OnHasExplodedChanged);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _hasExplodedChangedDisposable.Dispose();
        }

        private void OnHasExplodedChanged(bool oldHasExploded, bool hasExploded)
        {
            if (hasExploded == false)
                return;

            Instantiate(
                _explosionEffectPrefab,
                _effectSpawnPoint.position,
                Quaternion.identity);
        }
    }
}