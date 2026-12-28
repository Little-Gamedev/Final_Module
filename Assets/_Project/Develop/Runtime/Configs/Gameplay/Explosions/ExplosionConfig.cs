using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Explosions
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Explosions/NewExplosionConfig", fileName = "ExplosionConfig")]
    public class ExplosionConfig : ScriptableObject
    {
        [field: SerializeField, Min(0.1f)] public float Radius { get; private set; } = 3;

        [field: SerializeField, Min(1)] public float Damage { get; private set; } = 25;

        [field: SerializeField] public ParticleSystem EffectPrefab { get; private set; }
    }
}