using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using Application.Events;
using MessagePipe;
using Domain.Models;
using Domain.Rules;
using UnityEngine;

namespace Application.Services
{
    public class EconomyService
    {
        private readonly ISubscriber<BuildingPlacedEvent> _placedSub;
        private readonly ISubscriber<BuildingRemovedEvent> _removedSub;
        private readonly ISubscriber<BuildingUpgradedEvent> _upgradedSub;
        private readonly IPublisher<GoldUpdatedEvent> _goldPub;

        private int _gold = 100;
        private readonly List<BuildingData> _buildings = new();

        public EconomyService(
            ISubscriber<BuildingPlacedEvent> placedSub,
            ISubscriber<BuildingRemovedEvent> removedSub,
            ISubscriber<BuildingUpgradedEvent> upgradedSub,
            IPublisher<GoldUpdatedEvent> goldPub)
        {
            _placedSub = placedSub;
            _removedSub = removedSub;
            _upgradedSub = upgradedSub;
            _goldPub = goldPub;

            Subscribe();
            _goldPub.Publish(new GoldUpdatedEvent(_gold));
        }

        private void Subscribe()
        {
            _placedSub.Subscribe(e =>
            {
                Debug.LogError("Add building to state");
                _buildings.Add(e.Data);
            });//.di.AddToDisposer();
            _removedSub.Subscribe(e => _buildings.RemoveAll(b => b.Position == e.Position));//.AddToDisposer();
            _upgradedSub.Subscribe(e => { }); //.AddToDisposer(); // already modified in data
        }

        public async UniTask StartIncomeLoop(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(2), cancellationToken: cancellationToken);

                var income = 0;
                foreach (var b in _buildings)
                    income += BuildingUpgradeRules.GetIncome(b.Type, b.Level);

                _gold += income;
                _goldPub.Publish(new GoldUpdatedEvent(_gold));
            }
        }

        public int GetGold() => _gold;
        public IReadOnlyList<BuildingData> GetBuildings() => _buildings;
    }
}