
using Domain.Gameplay.Models;

namespace Application.Events
{
    public record PointerClickedEvent(GridPosition? Position);
    public record PointerHoverEvent(GridPosition? Position);
}