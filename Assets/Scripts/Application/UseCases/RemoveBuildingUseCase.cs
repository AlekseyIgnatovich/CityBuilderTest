using Application.Events;
using MessagePipe;

namespace Application.UseCases
{
    public class RemoveBuildingUseCase
    {
        private readonly IPublisher<BuildingRemovedEvent> _publisher;
       
        public RemoveBuildingUseCase(IPublisher<BuildingRemovedEvent> publisher,  
            ISubscriber<RemoveBuildingUseCaseDTO> tdoSubscriber)
        {
            _publisher = publisher;
            tdoSubscriber.Subscribe(Execute);
        }

        private void Execute(RemoveBuildingUseCaseDTO data)
        {
            _publisher.Publish(new BuildingRemovedEvent(data.position));
        }
    }
}