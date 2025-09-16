using System.Linq;
using Application.Events;
using Application.Services;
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
        private readonly GameConf _gameConf;
        private readonly IPublisher<GoldUpdatedEvent> _goldPublisher;
        private readonly ISubscriber<PlaceBuildingUseCaseDTO> _placeBuildingUseCase;
        
        public PlaceBuildingUseCase(
            ISubscriber<PlaceBuildingUseCaseDTO> placeBuildingUseCase,
            IPublisher<BuildingPlacedEvent> placedPublisher,
            IPublisher<InsufficientGoldEvent> insufficientPublisher,
            IGridRules gridRules,
            IPublisher<GoldUpdatedEvent> goldPublisher,
            GameConf gameConf)
        {
            _placeBuildingUseCase = placeBuildingUseCase;
            _placedPublisher = placedPublisher;
            _insufficientPublisher = insufficientPublisher;
            _gridRules = gridRules;
            _goldPublisher = goldPublisher;
            _gameConf = gameConf;

            _placeBuildingUseCase.Subscribe(ExecuteDto);
        }

        private void ExecuteDto(PlaceBuildingUseCaseDTO dataEvent)
        {
            if (!_gridRules.IsWithinBounds(dataEvent.position)) return ;

            var building = _gameConf.buildings.FirstOrDefault(b=>b.BuildingType==dataEvent.type);
            var cost = building.Levels[0].Cost;
            if (!cost.CanAfford(dataEvent.currentGold))
            {
                _insufficientPublisher.Publish(new InsufficientGoldEvent(cost.Gold, dataEvent.currentGold));
                //return false;
            }

            //if (_economyService.TryBuy(cost.Gold))
            {
                // Создаём данные здания
                var data = new BuildingData(dataEvent.type, level: 1, dataEvent.position);
                _placedPublisher.Publish(new BuildingPlacedEvent(data, cost.Gold));
            }

            //return true;
        }

        /*public bool Execute(BuildingType type, GridPosition position, int currentGold)
        {
            if (!_gridRules.IsWithinBounds(position)) return false;

            var building = _gameConf.buildings.FirstOrDefault(b=>b.BuildingType==type);
            var cost = building.Levels[0].Cost;
            if (!cost.CanAfford(currentGold))
            {
                _insufficientPublisher.Publish(new InsufficientGoldEvent(cost.Gold, currentGold));
                return false;
            }

            //if (_economyService.TryBuy(cost.Gold))
            {
                // Создаём данные здания
                var data = new BuildingData(type, level: 1, position);
                _placedPublisher.Publish(new BuildingPlacedEvent(data, cost.Gold));
            }

            return true;
        }*/
    }
}