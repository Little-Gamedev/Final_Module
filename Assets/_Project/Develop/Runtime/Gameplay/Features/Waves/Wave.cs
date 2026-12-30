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

        private readonly EnemiesFactory _enemiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;

        private readonly Entity _building;

        private readonly Dictionary<Entity, IDisposable> _aliveEnemies = new();

        private readonly ReactiveEvent _completed = new();

        private bool _inProcess;

        public Wave(
            WaveConfig config,
            EnemiesFactory enemiesFactory,
            EntitiesLifeContext entitiesLifeContext,
            Entity building)
        {
            _config = config;
            _enemiesFactory = enemiesFactory;
            _entitiesLifeContext = entitiesLifeContext;
            _building = building;
        }

        public IReadOnlyEvent Completed => _completed;

        public bool InProcess => _inProcess;

        public int AliveEnemiesCount => _aliveEnemies.Count;

        public void Start(Action<Entity, int> onEnemySpawned = null)
        {
            if (_inProcess)
                throw new InvalidOperationException("Волна уже запущена");

            ValidateConfig();

            SpawnEnemies(onEnemySpawned);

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

        private void ValidateConfig()
        {
            if (_config.EnemiesCount == 0)
                throw new InvalidOperationException(
                    $"В конфигурации {_config.name} отсутствуют противники");

            for (int i = 0; i < _config.EnemiesCount; i++)
            {
                if (_config.EnemyConfigs[i] == null)
                    throw new InvalidOperationException(
                        $"В конфигурации {_config.name} не назначен противник с индексом {i}");
            }
        }

        private void SpawnEnemies(Action<Entity, int> onEnemySpawned)
        {
            float angleStep = 360f / _config.EnemiesCount;

            for (int i = 0; i < _config.EnemiesCount; i++)
            {
                EntityConfig enemyConfig = _config.EnemyConfigs[i];

                float angle = angleStep * i;

                Vector3 position = GetSpawnPosition(angle);

                Entity enemy = SpawnEnemy(position, enemyConfig);

                onEnemySpawned?.Invoke(enemy, i);
            }
        }

        private Entity SpawnEnemy(Vector3 position, EntityConfig config)
        {
            Entity enemy = _enemiesFactory.Create(
                position,
                config,
                _building);

            IDisposable subscription = enemy.IsDead.Subscribe(
                (oldValue, newValue) => OnEnemyDeathChanged(enemy, newValue));

            _aliveEnemies.Add(enemy, subscription);

            return enemy;
        }

        private Vector3 GetSpawnPosition(float angle)
        {
            Vector3 direction =
                Quaternion.AngleAxis(angle, Vector3.up) * Vector3.forward;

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