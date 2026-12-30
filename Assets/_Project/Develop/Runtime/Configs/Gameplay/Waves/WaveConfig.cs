using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Waves
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Waves/NewWaveConfig", fileName = "WaveConfig")]
    public class WaveConfig : ScriptableObject
    {
        [field: SerializeField, Min(0.1f)] public float SpawnRadius { get; private set; } = 10;

        [SerializeField] private List<EntityConfig> _enemyConfigs = new();

        public IReadOnlyList<EntityConfig> EnemyConfigs => _enemyConfigs;

        public int EnemiesCount => _enemyConfigs.Count;
    }
}