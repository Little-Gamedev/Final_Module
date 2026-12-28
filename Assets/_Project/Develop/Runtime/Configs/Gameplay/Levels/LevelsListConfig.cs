using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Levels
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Levels/NewLevelsListConfig", fileName = "LevelsListConfig")]
    public class LevelsListConfig : ScriptableObject
    {
        [SerializeField] private List<LevelConfig> _levels = new();

        public IReadOnlyList<LevelConfig> Levels => _levels;

        public LevelConfig GetBy(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > _levels.Count)
                throw new ArgumentOutOfRangeException(nameof(levelNumber));

            int levelIndex = levelNumber - 1;

            LevelConfig levelConfig = _levels[levelIndex];

            if (levelConfig == null)
                throw new InvalidOperationException($"Не назначена конфигурация уровня {levelNumber}");

            return levelConfig;
        }

        public int GetRandomLevelNumber()
        {
            if (_levels.Count == 0)
                throw new InvalidOperationException("Список конфигураций уровней пуст");

            return Random.Range(1, _levels.Count + 1);
        }
    }
}