using ContractsInterfaces.DomainGameplay;
using Domain.Gameplay.Models;
using System.Collections.Generic;

namespace Infrastructure.Adapters
{
    /// <summary>
    /// Реализация правил сетки для использования в Use Cases.
    /// </summary>
    public class GridRulesAdapter : IGridRules
    {
        public const int Width = 32;
        public const int Height = 32;

        public bool IsWithinBounds(GridPosition pos)
        {
            return pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;
        }

        public bool IsCellOccupied(GridPosition pos, HashSet<GridPosition> occupied)
        {
            return occupied.Contains(pos);
        }
    }
}