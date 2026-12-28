using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Entities/NewEnemyConfig", fileName = "EnemyConfig")]
    public class EnemyConfig : EntityConfig
    {
        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/Enemy";

        [field: SerializeField, Min(1)] public float MaxHealth { get; private set; } = 50;

        [field: SerializeField, Min(0.1f)] public float MoveSpeed { get; private set; } = 2;

        [field: SerializeField, Min(0)] public float RotationSpeed { get; private set; } = 900;

        [field: SerializeField, Min(0)] public float DeathProcessTime { get; private set; } = 2.4f;

        [field: SerializeField, Min(0.1f)] public float ExplosionDistance { get; private set; } = 2;

        [field: SerializeField, Min(1)] public float ExplosionDamage { get; private set; } = 25;
    }
}