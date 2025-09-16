using System;
using System.Collections.Generic;
using R3;
using Application.Events;
using MessagePipe;
using Domain.Models;
using Domain.Rules;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Application.Services
{
    public class EconomyService : IInitializable, ITickable, IDisposable
    {
        private readonly ISubscriber<BuildingPlacedEvent> _placedSub;
        private readonly ISubscriber<BuildingRemovedEvent> _removedSub;
        private readonly ISubscriber<BuildingUpgradedEvent> _upgradedSub;
        private readonly ISubscriber<SpendGoldEvent> _spendGoldSub;
        private readonly IPublisher<GoldUpdatedEvent> _goldPub;

        private int _gold;
        private readonly List<BuildingData> _buildings = new();
        private readonly CompositeDisposable _disposables = new();
        
        private float _lastIncomeTime;

        [Inject]
        public EconomyService(
            ISubscriber<BuildingPlacedEvent> placedSub,
            ISubscriber<BuildingRemovedEvent> removedSub,
            ISubscriber<BuildingUpgradedEvent> upgradedSub,
            ISubscriber<SpendGoldEvent> spendGoldSub,
            IPublisher<GoldUpdatedEvent> goldPub)
        {
            _placedSub = placedSub;
            _removedSub = removedSub;
            _upgradedSub = upgradedSub;
            _spendGoldSub = spendGoldSub;
            _goldPub = goldPub;
        }
        
        public void Initialize()
        {
            _gold = 100;
            _goldPub.Publish(new GoldUpdatedEvent(_gold));

            Debug.LogError($"Initialize Gold: {_gold}");
            
            _spendGoldSub.Subscribe(e => { }).AddTo(_disposables);
            _placedSub.Subscribe(PlaceBuilding).AddTo(_disposables);
            _removedSub.Subscribe(e => _buildings.RemoveAll(b => b.Position == e.Position)).AddTo(_disposables);
            _upgradedSub.Subscribe(e => { }).AddTo(_disposables);

            //StartIncomeLoop();
        }

        private void PlaceBuilding(BuildingPlacedEvent e)
        {
            _buildings.Add(e.Data);
            
            _gold -= e.Cost;
            Debug.LogError($"TryBuy: {_gold}, Income: -{e.Cost}");

            _goldPub.Publish(new GoldUpdatedEvent(_gold));
        }

        public void Tick()
        {
            if (Time.time - _lastIncomeTime >= 2f)
            {
                var income = 0;
                foreach (var b in _buildings)
                    income += BuildingUpgradeRules.GetIncome(b.Type, b.Level);

                _gold += income;
                Debug.LogError($"Tick Gold: {_gold}");

                _goldPub.Publish(new GoldUpdatedEvent(_gold));

                _lastIncomeTime = Time.time;
            }
        }

        /*public void StartIncomeLoop()
        {
            Observable.EveryUpdate()
                .Subscribe(_ =>
                {
                    var income = 0;
                    foreach (var building in _buildings)
                    {
                        income += BuildingUpgradeRules.GetIncome(building.Type, building.Level);
                    }

                    _gold += income;
                    Debug.LogError($"PublishGold: {_gold}  {income}");

                    _goldPub.Publish(new GoldUpdatedEvent(_gold));
                })
                .AddTo(_disposables);
        }*/
        
        
        public int GetGold()
        {
            Debug.LogError($"GetGold: {_gold}");
            
            return _gold;
        }
        

        public IReadOnlyList<BuildingData> GetBuildings() => _buildings;

        public void Dispose()
        {
            _disposables?.Dispose();
        }
    }
}