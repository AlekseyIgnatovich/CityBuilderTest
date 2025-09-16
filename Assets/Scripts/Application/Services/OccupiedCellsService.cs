using System.Collections.Generic;
using Domain.Gameplay.Models;
using UnityEngine;

namespace Application.Services
{
    public class OccupiedCellsService
    {
        public readonly HashSet<GridPosition> OccupiedCells = new();
    }
}
