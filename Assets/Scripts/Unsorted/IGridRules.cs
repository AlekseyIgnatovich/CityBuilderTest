using Domain.Gameplay.Models;
using System.Collections.Generic;

namespace ContractsInterfaces.DomainGameplay
{
    public interface IGridRules
    {
        bool IsWithinBounds(GridPosition pos);
        bool IsCellOccupied(GridPosition pos, HashSet<GridPosition> occupied);
    }
}