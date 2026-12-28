using Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Entities/NewMineConfig", fileName = "MineConfig")]
    public class MineConfig : EntityConfig
    {
        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/Mine";

        [field: SerializeField, Min(1)] public int Price { get; private set; } = 10;

        [field: SerializeField, Min(0.1f)] public float TriggerRadius { get; private set; } = 2;

        [field: SerializeField] public ExplosionConfig ExplosionConfig { get; private set; }
    }
}