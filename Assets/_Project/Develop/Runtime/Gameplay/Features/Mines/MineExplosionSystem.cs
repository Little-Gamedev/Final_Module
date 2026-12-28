using Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosion;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Mines
{
    public class MineExplosionSystem : IInitializableSystem, IDisposableSystem
    {
        private readonly ExplosionService _explosionService;

        private Transform _transform;
        private ExplosionConfig _explosionConfig;

        private ReactiveVariable<bool> _hasExploded;
        private ReactiveEvent _explosionRequest;

        private IDisposable _requestDisposable;

        public MineExplosionSystem(ExplosionService explosionService)
        {
            _explosionService = explosionService;
        }

        public void OnInit(Entity entity)
        {
            _transform = entity.Transform;
            _explosionConfig = entity.MineExplosionConfig;

            _hasExploded = entity.HasExploded;
            _explosionRequest = entity.MineExplosionRequest;

            _requestDisposable = _explosionRequest.Subscribe(OnExplosionRequest);
        }

        public void OnDispose()
        {
            _requestDisposable.Dispose();
        }

        private void OnExplosionRequest()
        {
            if (_hasExploded.Value)
                return;

            _hasExploded.Value = true;

            _explosionService.Explode(_transform.position, _explosionConfig);
        }
    }
}