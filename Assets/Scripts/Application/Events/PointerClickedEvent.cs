
using Domain.Gameplay.Models;
using UnityEngine;

namespace Application.Events
{
    public record PointerClickedEvent(GridPosition? Position, bool up);
    public record PointerHoverEvent(Vector2? MousePosition, GridPosition? GridPosition);
}