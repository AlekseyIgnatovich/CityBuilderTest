using Domain.Rules;
using Application.Events;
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

            moveBuildingUseCaseDto.Subscribe(Execute);
        }

        private void Execute(MoveBuildingUseCaseDTO dataEvent)
        {
            if (!GridRules.IsWithinBounds(dataEvent.newPosition)) return;
            if (GridRules.IsCellOccupied(dataEvent.newPosition, dataEvent.occupied)) return;

            _removePub.Publish(new BuildingRemovedEvent(dataEvent.data.Position));
            dataEvent.data.Position = dataEvent.newPosition;
            _placePub.Publish(new BuildingPlacedEvent(dataEvent.data, 0));
        }
    }
}