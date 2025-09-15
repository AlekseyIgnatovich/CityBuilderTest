using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Application.Events;
using MessagePipe;
using UnityEngine;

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
        private readonly EconomyService _economy;

        private readonly IPublisher<SaveCompletedEvent> _saveCompletedPublisher;
        private readonly IPublisher<LoadCompletedEvent> _loadCompletedPublisher;
        private readonly IPublisher<BuildingPlacedEvent> _placedPublisher;
        private readonly IPublisher<BuildingRemovedEvent> _removedPublisher;

        private const string SaveKey = "CityBuilderState";

        public SaveLoadService(
            EconomyService economy,
            IPublisher<SaveCompletedEvent> saveCompletedPublisher,
            IPublisher<LoadCompletedEvent> loadCompletedPublisher,
            IPublisher<BuildingPlacedEvent> placedPublisher,
            IPublisher<BuildingRemovedEvent> removedPublisher)
        {
            _economy = economy;
            _saveCompletedPublisher = saveCompletedPublisher;
            _loadCompletedPublisher = loadCompletedPublisher;
            _placedPublisher = placedPublisher;
            _removedPublisher = removedPublisher;
        }

        /// <summary>
        /// Асинхронное сохранение текущего состояния.
        /// </summary>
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

            // Только событие о завершении сохранения
            _saveCompletedPublisher.Publish(new SaveCompletedEvent());
        }

        /// <summary>
        /// Асинхронная загрузка состояния.
        /// </summary>
        public async UniTask Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return;

            var json = PlayerPrefs.GetString(SaveKey);
            var state = JsonConvert.DeserializeObject<GameState>(json);

            if (state == null) return;

            // Удаляем все текущие здания через события
            foreach (var building in _economy.GetBuildings())
            {
                _removedPublisher.Publish(new BuildingRemovedEvent(building.Position));
            }

            // Воссоздаём здания
            foreach (var buildingData in state.Buildings)
            {
                _placedPublisher.Publish(new BuildingPlacedEvent(buildingData));
            }

            // Обновляем золото? (лучше отдельным событием, но пока просто присвоим)
            // Если нужно — можно добавить GoldUpdatedEvent

            // Сигнализируем, что загрузка завершена
            _loadCompletedPublisher.Publish(new LoadCompletedEvent());
        }
    }
}