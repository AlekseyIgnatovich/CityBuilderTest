using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Application.Events;
using MessagePipe;
using UnityEngine;
using VContainer;

namespace Application.Services
{
    [Serializable]
    public class GameState
    {
        public int Gold;
        public List<Domain.Models.BuildingData> Buildings;
    }

    /// <summary>
    /// Сервис сохранения и загрузки состояния игры.
    /// </summary>
    public class SaveLoadService
    {
        [Inject] private readonly EconomyService _economy;

        private readonly IPublisher<SaveCompletedEvent> _saveCompletedPublisher;
        private readonly IPublisher<LoadCompletedEvent> _loadCompletedPublisher;
        private readonly IPublisher<BuildingPlacedEvent> _placedPublisher;
        private readonly IPublisher<BuildingRemovedEvent> _removedPublisher;

        private const string SaveKey = "CityBuilderState";

        public SaveLoadService(
            IPublisher<SaveCompletedEvent> saveCompletedPublisher,
            IPublisher<LoadCompletedEvent> loadCompletedPublisher,
            IPublisher<BuildingPlacedEvent> placedPublisher,
            IPublisher<BuildingRemovedEvent> removedPublisher)
        {
            _saveCompletedPublisher = saveCompletedPublisher;
            _loadCompletedPublisher = loadCompletedPublisher;
            _placedPublisher = placedPublisher;
            _removedPublisher = removedPublisher;
        }

        public async UniTask Save()
        {
            var state = new GameState
            {
                Gold = _economy.GetGold(),
                Buildings = new List<Domain.Models.BuildingData>(_economy.GetBuildings())
            };

            var json = JsonConvert.SerializeObject(state);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();

            _saveCompletedPublisher.Publish(new SaveCompletedEvent());
        }

        public void Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return;

            var json = PlayerPrefs.GetString(SaveKey);
            var state = JsonConvert.DeserializeObject<GameState>(json);

            if (state == null) return;

            var buildings = _economy.GetBuildings().ToArray();
            foreach (var building in buildings)
            {
                _removedPublisher.Publish(new BuildingRemovedEvent(building.Position));
            }

            foreach (var buildingData in state.Buildings)
            {
                _placedPublisher.Publish(new BuildingPlacedEvent(buildingData, 0));
            }

            _loadCompletedPublisher.Publish(new LoadCompletedEvent());
        }
    }
}