using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Waves
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Waves/NewWaveConfig", fileName = "WaveConfig")]
    public class WaveConfig : ScriptableObject
    {
        [field: SerializeField, Min(1)] public int EnemiesCount { get; private set; } = 3;

        [field: SerializeField, Min(0.1f)] public float SpawnRadius { get; private set; } = 10;
    }
}