using System.Collections.Generic;
using Domain.Gameplay.Models;
using Domain.Models;

namespace Domain.Rules
{
    public static class GridRules//ToDo: инъекция вместо константы
    {
        public const int Width = 32; 
        public const int Height = 32;

        public static bool IsWithinBounds(GridPosition pos) =>
            pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;

        public static bool IsCellOccupied(GridPosition pos, HashSet<GridPosition> occupied) =>
            occupied.Contains(pos);
    }
}