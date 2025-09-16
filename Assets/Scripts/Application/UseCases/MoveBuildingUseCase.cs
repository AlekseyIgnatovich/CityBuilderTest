using System.Collections.Generic;
using Domain.Rules;
using Application.Events;
using Domain.Gameplay.Models;
using Domain.Models;
using MessagePipe;

namespace Application.UseCases
{
    public class MoveBuildingUseCase
    {
        private readonly IPublisher<BuildingRemovedEvent> _removePub;
        private readonly IPublisher<BuildingPlacedEvent> _placePub;

        public MoveBuildingUseCase(IPublisher<BuildingRemovedEvent> removePub,
            IPublisher<BuildingPlacedEvent> placePub,
            ISubscriber<MoveBuildingUseCaseDTO> moveBuildingUseCaseDto)
        {
            _removePub = removePub;
            _placePub = placePub;

            moveBuildingUseCaseDto.Subscribe(ExecuteTDO);
        }

        private void ExecuteTDO(MoveBuildingUseCaseDTO dataEvent)
        {
            if (!GridRules.IsWithinBounds(dataEvent.newPosition)) return;
            if (GridRules.IsCellOccupied(dataEvent.newPosition, dataEvent.occupied)) return;

            _removePub.Publish(new BuildingRemovedEvent(dataEvent.data.Position));
            dataEvent.data.Position = dataEvent.newPosition;
            _placePub.Publish(new BuildingPlacedEvent(dataEvent.data, 0));
        }
        
        public bool Execute(BuildingData data, GridPosition newPosition, HashSet<GridPosition> occupied)
        {
            if (!GridRules.IsWithinBounds(newPosition)) return false;
            if (GridRules.IsCellOccupied(newPosition, occupied)) return false;

            _removePub.Publish(new BuildingRemovedEvent(data.Position));
            data.Position = newPosition;
            _placePub.Publish(new BuildingPlacedEvent(data, 0));
            return true;
        }
    }
}