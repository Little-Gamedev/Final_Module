using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Entities/NewToxicPuddleConfig", fileName = "ToxicPuddleConfig")]
    public class ToxicPuddleConfig : EntityConfig
    {
        [field: SerializeField] public string PrefabPath { get; private set; } = "Entities/ToxicPuddle";

        [field: SerializeField, Min(1)] public int Price { get; private set; } = 15;

        [field: SerializeField, Min(0.1f)] public float Radius { get; private set; } = 2;

        [field: SerializeField, Min(1)] public float Damage { get; private set; } = 10;

        [field: SerializeField, Min(0.1f)] public float DamageInterval { get; private set; } = 0.5f;
    }
}