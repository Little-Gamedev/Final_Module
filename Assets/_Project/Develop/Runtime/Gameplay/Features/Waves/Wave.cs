using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Waves;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Waves
{
    public class Wave : IDisposable
    {
        private readonly WaveConfig _config;
        private readonly EnemyConfig _enemyConfig;

        private readonly EnemiesFactory _enemiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;

        private readonly Entity _building;

        private readonly Dictionary<Entity, IDisposable> _aliveEnemies = new();

        private readonly ReactiveEvent _completed = new();

        private bool _inProcess;

        public Wave(
            WaveConfig config,
            EnemyConfig enemyConfig,
            EnemiesFactory enemiesFactory,
            EntitiesLifeContext entitiesLifeContext,
            Entity building)
        {
            _config = config;
            _enemyConfig = enemyConfig;
            _enemiesFactory = enemiesFactory;
            _entitiesLifeContext = entitiesLifeContext;
            _building = building;
        }

        public IReadOnlyEvent Completed => _completed;

        public bool InProcess => _inProcess;

        public int AliveEnemiesCount => _aliveEnemies.Count;

        public void Start()
        {
            if (_inProcess)
                throw new InvalidOperationException("Волна уже запущена");

            SpawnEnemies();

            _inProcess = true;
        }

        public void Update(float deltaTime)
        {
            if (_inProcess == false)
                return;

            if (_aliveEnemies.Count == 0)
                ProcessEnd();
        }

        public void Cleanup()
        {
            _inProcess = false;

            foreach (KeyValuePair<Entity, IDisposable> item in _aliveEnemies)
            {
                item.Value.Dispose();

                _entitiesLifeContext.Release(item.Key);
            }

            _aliveEnemies.Clear();
        }

        public void Dispose()
        {
            _inProcess = false;

            foreach (IDisposable subscription in _aliveEnemies.Values)
                subscription.Dispose();

            _aliveEnemies.Clear();
        }

        private void SpawnEnemies()
        {
            float angleStep = 360f / _config.EnemiesCount;

            for (int i = 0; i < _config.EnemiesCount; i++)
            {
                float angle = angleStep * i;

                Vector3 position = GetSpawnPosition(angle);

                Entity enemy = _enemiesFactory.Create(
                    position,
                    _enemyConfig,
                    _building);

                IDisposable subscription = enemy.IsDead.Subscribe(
                    (oldValue, newValue) => OnEnemyDeathChanged(enemy, newValue));

                _aliveEnemies.Add(enemy, subscription);
            }
        }

        private Vector3 GetSpawnPosition(float angle)
        {
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward;

            return _building.Transform.position + direction * _config.SpawnRadius;
        }

        private void OnEnemyDeathChanged(Entity enemy, bool isDead)
        {
            if (isDead == false)
                return;

            if (_aliveEnemies.TryGetValue(enemy, out IDisposable subscription) == false)
                return;

            subscription.Dispose();

            _aliveEnemies.Remove(enemy);
        }

        private void ProcessEnd()
        {
            _inProcess = false;

            _completed.Invoke();
        }
    }
}