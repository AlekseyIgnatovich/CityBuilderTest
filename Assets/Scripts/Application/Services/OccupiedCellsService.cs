using System.Collections.Generic;
using Domain.Gameplay.Models;

namespace Application.Services
{
    public class OccupiedCellsService
    {
        public readonly HashSet<GridPosition> OccupiedCells = new();
    }
}
