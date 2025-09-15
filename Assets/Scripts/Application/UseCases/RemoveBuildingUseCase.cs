using Domain.Models;
using Application.Events;
using Domain.Gameplay.Models;
using MessagePipe;

namespace Application.UseCases
{
    public class RemoveBuildingUseCase
    {
        private readonly IPublisher<BuildingRemovedEvent> _publisher;

        public RemoveBuildingUseCase(IPublisher<BuildingRemovedEvent> publisher)
        {
            _publisher = publisher;
        }

        public void Execute(GridPosition position)
        {
            _publisher.Publish(new BuildingRemovedEvent(position));
        }
    }
}