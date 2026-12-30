using Assets._Project.Develop.Runtime.Configs.Meta.PermanentAbilities;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Meta.Features.PermanentAbilities;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.PermanentAbilities
{
    public class RunAbilities
    {
        private readonly float _buildingHealPercent;

        private readonly float _firstStrikeDamagePercent;
        private readonly int _firstStrikeEnemiesCount;

        private readonly float _explosionBoostPercent;

        public RunAbilities(
            PermanentAbilitiesService permanentAbilitiesService,
            PermanentAbilitiesConfig config)
        {
            if (permanentAbilitiesService.IsPurchased(PermanentAbilityTypes.BuildingHeal))
            {
                _buildingHealPercent = config.BuildingHealPercent;
            }

            if (permanentAbilitiesService.IsPurchased(PermanentAbilityTypes.FirstStrike))
            {
                _firstStrikeDamagePercent = config.FirstStrikeDamagePercent;
                _firstStrikeEnemiesCount = config.FirstStrikeEnemiesCount;
            }

            if (permanentAbilitiesService.IsPurchased(PermanentAbilityTypes.ExplosionBoost))
            {
                _explosionBoostPercent = config.ExplosionBoostPercent;
            }
        }

        public void ApplyBuildingHeal(Entity building)
        {
            if (_buildingHealPercent <= 0)
                return;

            if (building.IsDead.Value || building.CurrentHealth.Value <= 0)
                return;

            float maxHealth = building.MaxHealth.Value;
            float currentHealth = building.CurrentHealth.Value;

            if (currentHealth >= maxHealth)
                return;

            float healAmount = maxHealth * _buildingHealPercent / 100f;

            building.CurrentHealth.Value =
                Mathf.Min(currentHealth + healAmount, maxHealth);
        }

        public void ApplyFirstStrike(Entity enemy, int enemyIndex)
        {
            if (enemyIndex >= _firstStrikeEnemiesCount)
                return;

            if (enemy.IsDead.Value || enemy.CurrentHealth.Value <= 0)
                return;

            float damage =
                enemy.MaxHealth.Value * _firstStrikeDamagePercent / 100f;

            enemy.TakeDamageRequest.Invoke(damage);
        }

        public float GetPlayerExplosionDamage(float baseDamage)
        {
            float additionalDamage = baseDamage * _explosionBoostPercent / 100f;

            return baseDamage + additionalDamage;
        }
    }
}