using System.Collections.Generic;
using Domain.Models;
using UnityEngine;

namespace Domain.Rules
{
    public static class BuildingUpgradeRules
    {
        private static readonly Dictionary<BuildingType, List<int>> UpgradeCosts = new()
        {
            { BuildingType.House, new() { 50, 100 } }, // Lv1→Lv2, Lv2→Lv3
            { BuildingType.Farm, new() { 40, 80 } },
            { BuildingType.Mine, new() { 60, 120 } }
        };

        private static readonly Dictionary<BuildingType, List<int>> Incomes = new()
        {
            { BuildingType.House, new() { 1, 2, 4 } },
            { BuildingType.Farm, new() { 2, 4, 6 } },
            { BuildingType.Mine, new() { 3, 6, 9 } }
        };

        public static bool CanUpgrade(BuildingType type, int currentLevel) =>
            GetMaxLevel(type) > currentLevel;

        public static int GetUpgradeCost(BuildingType type, int currentLevel)
        {
            var costs = UpgradeCosts[type];
            return currentLevel < costs.Count ? costs[currentLevel] : int.MaxValue;
        }

        public static int GetIncome(BuildingType type, int level) =>
            Incomes[type][Mathf.Min(level, Incomes[type].Count - 1)];

        public static int GetMaxLevel(BuildingType type) => UpgradeCosts[type].Count + 1;
    }
}