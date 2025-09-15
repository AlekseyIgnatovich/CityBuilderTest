using System;
using Domain.Gameplay.Models;

namespace Domain.Models
{
    [Serializable]
    public class BuildingData
    {
        public BuildingType Type { get; set; }
        public int Level { get; set; }
        public GridPosition Position { get; set; }

        public BuildingData(BuildingType type, int level, GridPosition position)
        {
            Type = type;
            Level = level;
            Position = position;
        }
    }
}