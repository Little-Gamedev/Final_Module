using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Waves;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Levels
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Levels/NewLevelConfig", fileName = "LevelConfig")]
    public class LevelConfig : ScriptableObject
    {
        [field: SerializeField, Min(1)] public float BuildingHealth { get; private set; } = 100;

        [field: SerializeField] public ExplosionConfig PlayerExplosionConfig { get; private set; }

        [field: SerializeField] public MineConfig MineConfig { get; private set; }

        [field: SerializeField] public TurretConfig TurretConfig { get; private set; }

        [field: SerializeField] public ToxicPuddleConfig ToxicPuddleConfig { get; private set; }

        [field: SerializeField, Min(0.1f)] public float RestDuration { get; private set; } = 10;

        [field: SerializeField, Min(1)] public int VictoryGoldReward { get; private set; } = 50;

        [field: SerializeField, Min(1)] public int VictoryDiamondReward { get; private set; } = 10;

        [SerializeField] private List<WaveConfig> _waveConfigs = new();

        public IReadOnlyList<WaveConfig> WaveConfigs => _waveConfigs;
    }
}