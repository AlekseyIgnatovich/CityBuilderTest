using System.Collections.Generic;
using Application.Events;
using ContractsInterfaces.DomainGameplay;
using Cysharp.Threading.Tasks;
using Domain.Gameplay.Models;
using Domain.Models;
using MessagePipe;

namespace UseCases.Gameplay
{
    public class PlaceBuildingUseCase
    {
        private readonly IPublisher<BuildingPlacedEvent> _placedPublisher;
        private readonly IPublisher<InsufficientGoldEvent> _insufficientPublisher;
        private readonly IGridRules _gridRules;

        // 💰 Стоимость теперь хранится здесь
        private readonly Dictionary<BuildingType, Cost> _costs = new()
        {
            { BuildingType.House, new Cost(50) },
            { BuildingType.Farm,  new Cost(40) },
            { BuildingType.Mine,   new Cost(60) }
        };

        public PlaceBuildingUseCase(
            IPublisher<BuildingPlacedEvent> placedPublisher,
            IPublisher<InsufficientGoldEvent> insufficientPublisher,
            IGridRules gridRules)
        {
            _placedPublisher = placedPublisher;
            _insufficientPublisher = insufficientPublisher;
            _gridRules = gridRules;
        }

        public async UniTask<bool> Execute(BuildingType type, GridPosition position, int currentGold)
        {
            if (!_gridRules.IsWithinBounds(position)) return false;

            if (!_costs.TryGetValue(type, out var cost) || !cost.CanAfford(currentGold))
            {
                _insufficientPublisher.Publish(new InsufficientGoldEvent(cost?.Gold ?? 0, currentGold));
                return false;
            }

            var data = new BuildingData(type, 1, position);
            _placedPublisher.Publish(new BuildingPlacedEvent(data));
            return true;
        }
    }
}