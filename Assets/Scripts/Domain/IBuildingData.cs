using Domain.Gameplay.Models;
using Domain.Models;

namespace ContractsInterfaces.DomainGameplay
{
    public interface IBuildingData
    {
        BuildingType Type { get; }
        int Level { get; }
        GridPosition Position { get; set; }
    }
}