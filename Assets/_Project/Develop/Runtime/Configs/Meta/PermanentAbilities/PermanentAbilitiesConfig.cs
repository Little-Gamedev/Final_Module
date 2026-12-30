using Assets._Project.Develop.Runtime.Meta.Features.PermanentAbilities;
using System;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Meta.PermanentAbilities
{
    [CreateAssetMenu(
        fileName = "PermanentAbilitiesConfig",
        menuName = "Configs/Meta/PermanentAbilities/PermanentAbilitiesConfig")]
    public class PermanentAbilitiesConfig : ScriptableObject
    {
        [field: Header("Building Heal")]
        [field: SerializeField, Min(1)]
        public int BuildingHealPrice { get; private set; }

        [field: SerializeField, Range(1, 100)]
        public int BuildingHealPercent { get; private set; }

        [field: Header("First Strike")]
        [field: SerializeField, Min(1)]
        public int FirstStrikePrice { get; private set; }

        [field: SerializeField, Range(1, 100)]
        public int FirstStrikeDamagePercent { get; private set; }

        [field: SerializeField, Min(1)]
        public int FirstStrikeEnemiesCount { get; private set; }

        [field: Header("Explosion Boost")]
        [field: SerializeField, Min(1)]
        public int ExplosionBoostPrice { get; private set; }

        [field: SerializeField, Min(1)]
        public int ExplosionBoostPercent { get; private set; }

        public int GetPrice(PermanentAbilityTypes type)
        {
            switch (type)
            {
                case PermanentAbilityTypes.BuildingHeal:
                    return BuildingHealPrice;

                case PermanentAbilityTypes.FirstStrike:
                    return FirstStrikePrice;

                case PermanentAbilityTypes.ExplosionBoost:
                    return ExplosionBoostPrice;

                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }
    }
}