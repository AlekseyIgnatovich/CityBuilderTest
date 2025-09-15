using System.Collections.Generic;
using Domain.Models;
using Domain.Rules;
using Application.Events;
using Domain.Gameplay.Models;
using MessagePipe;

namespace Application.UseCases
{
    public class MoveBuildingUseCase
    {
        private readonly IPublisher<BuildingRemovedEvent> _removePub;
        private readonly IPublisher<BuildingPlacedEvent> _placePub;

        public MoveBuildingUseCase(
            IPublisher<BuildingRemovedEvent> removePub,
            IPublisher<BuildingPlacedEvent> placePub)
        {
            _removePub = removePub;
            _placePub = placePub;
        }

        public bool Execute(BuildingData data, GridPosition newPosition, HashSet<GridPosition> occupied)
        {
            if (!GridRules.IsWithinBounds(newPosition)) return false;
            if (GridRules.IsCellOccupied(newPosition, occupied)) return false;

            _removePub.Publish(new BuildingRemovedEvent(data.Position));
            data.Position = newPosition;
            _placePub.Publish(new BuildingPlacedEvent(data));
            return true;
        }
    }
}