using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Entities/NewShooterEnemyConfig", fileName = "ShooterEnemyConfig")]
    public class ShooterEnemyConfig : EntityConfig
    {
        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/ShooterEnemy";

        [field: SerializeField, Min(1)] public float MaxHealth { get; private set; } = 50;

        [field: SerializeField, Min(0.1f)] public float MoveSpeed { get; private set; } = 2;

        [field: SerializeField, Min(0)] public float RotationSpeed { get; private set; } = 900;

        [field: SerializeField, Min(0)] public float DeathProcessTime { get; private set; } = 2.4f;

        [field: SerializeField, Min(0.1f)] public float AttackDistance { get; private set; } = 6;

        [field: SerializeField, Min(0.1f)] public float AttackInterval { get; private set; } = 3;

        [field: SerializeField, Min(1)] public float ProjectileDamage { get; private set; } = 10;

        [field: SerializeField, Min(0.1f)] public float ProjectileSpeed { get; private set; } = 8;
    }
}