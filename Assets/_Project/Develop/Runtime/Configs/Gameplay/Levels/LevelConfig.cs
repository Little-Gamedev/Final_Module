using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Levels
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Levels/NewLevelConfig", fileName = "LevelConfig")]
    public class LevelConfig : ScriptableObject
    {
        [field: SerializeField, Min(1)] public float BuildingHealth { get; private set; } = 100;

        [field: SerializeField] public EnemyConfig EnemyConfig { get; private set; }

        [field: SerializeField] public ExplosionConfig PlayerExplosionConfig { get; private set; }

        [field: SerializeField] public MineConfig MineConfig { get; private set; }
    }
}