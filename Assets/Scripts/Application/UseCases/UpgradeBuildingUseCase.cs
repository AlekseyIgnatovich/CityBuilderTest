using Application.Events;
using MessagePipe;

namespace Application.UseCases
{
    public class UpgradeBuildingUseCase
    {
        private readonly IPublisher<BuildingUpgradedEvent> _upgradedPub;
        private readonly IPublisher<InsufficientGoldEvent> _insufficientPub;

        public UpgradeBuildingUseCase(
            IPublisher<BuildingUpgradedEvent> upgradedPub,
            IPublisher<InsufficientGoldEvent> insufficientPub,
            ISubscriber<UpgradeBuildingUseCaseDTO> tdoSubscriber)
        {
            _upgradedPub = upgradedPub;
            _insufficientPub = insufficientPub;
        }

        public bool Execute(UpgradeBuildingUseCaseDTO data)
        {
           return true;
        }
    }
}