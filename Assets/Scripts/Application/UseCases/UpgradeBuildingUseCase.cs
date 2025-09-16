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
            //tdoSubscriber.Subscribe(Execute);
        }

        public bool Execute(UpgradeBuildingUseCaseDTO data)
        {
           /* if (!BuildingUpgradeRules.CanUpgrade(data.Type, data.Level))
                return false;

            var cost = BuildingUpgradeRules.GetUpgradeCost(data.Type, data.Level - 1);
            if (currentGold < cost)
            {
                _insufficientPub.Publish(new InsufficientGoldEvent(cost, currentGold));
                return false;
            }

            data.Level++;
            _upgradedPub.Publish(new BuildingUpgradedEvent(data));
            return true;*/
           
           return true;
        }
    }
}