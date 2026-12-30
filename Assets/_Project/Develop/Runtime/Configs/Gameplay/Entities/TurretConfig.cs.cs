using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Entities/NewTurretConfig", fileName = "TurretConfig")]
    public class TurretConfig : EntityConfig
    {
        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/Turret";

        [field: SerializeField, Min(1)] public int Price { get; private set; } = 20;

        [field: SerializeField, Min(1)] public float RotationSpeed { get; private set; } = 360;

        [field: SerializeField, Min(1)] public float ProjectileDamage { get; private set; } = 25;

        [field: SerializeField, Min(0.1f)] public float ProjectileSpeed { get; private set; } = 8;

        [field: SerializeField, Min(0.1f)] public float AttackInterval { get; private set; } = 1;
    }
}