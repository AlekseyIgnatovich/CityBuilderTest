using Domain.Models;
using System.Collections.Generic;

namespace Infrastructure.Adapters
{
    /// <summary>
    /// Фабрика для создания стоимости зданий.
    /// </summary>
    public class CostFactory
    {
        private readonly Dictionary<BuildingType, Cost> _costs = new()
        {
            { BuildingType.House, new Cost(50) },
            { BuildingType.Farm, new Cost(40) },
            { BuildingType.Mine, new Cost(60) }
        };

        public Cost Create(BuildingType type)
        {
            return _costs.TryGetValue(type, out var cost) ? cost : new Cost(999);
        }
    }
}