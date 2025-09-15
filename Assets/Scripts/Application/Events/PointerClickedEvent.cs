
using Domain.Gameplay.Models;

namespace Application.Events
{
    /// <summary>
    /// Событие: клик по экрану, преобразованный в позицию сетки.
    /// </summary>
    public record PointerClickedEvent(GridPosition Position);
}