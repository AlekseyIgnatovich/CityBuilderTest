// Assets/Scripts/Presentation/Gameplay/Presenters/CityBuilderPresenter.cs

using System;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using MessagePipe;
using R3;
using Cysharp.Threading.Tasks;
using Application.Events;
using UseCases.Gameplay;
using Application.Services;
using Presentation.Views;
using ContractsInterfaces.DomainGameplay;
using Domain.Gameplay.Models;
using System.Collections.Generic;
using Domain.Models;
using Infrastructure.Adapters;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Presentation.Gameplay.Presenters
{
    /// <summary>
    /// Главный презентер городского строителя.
    /// Управляет логикой постройки, перемещением, UI.
    /// </summary>
    public class CityBuilderPresenter : IStartable, IDisposable
    {
        private readonly PlaceBuildingUseCase _placeUseCase;
        private readonly EconomyService _economy;
        private readonly SaveLoadService _saveLoad;

        private readonly ISubscriber<PointerClickedEvent> _pointerSub;
        private readonly ISubscriber<BuildingPlacedEvent> _placedSub;
        private readonly ISubscriber<BuildingRemovedEvent> _removedSub;

        private readonly GridView _gridView;
        private readonly HudView _hud;
        private readonly BuildingInfoPanelView _infoPanel;

        private readonly IGridRules _gridRules;
        private readonly GameConf _gameConf;
        private readonly IBuildingPrefabFactory _buildingFactory;

        private readonly CompositeDisposable _disposables = new();

        private BuildingType _selectedType = BuildingType.House;
        private BuildingData _selectedBuilding;
        private readonly HashSet<GridPosition> _occupiedCells = new();
        private readonly Dictionary<GridPosition, GameObject> _visuals = new();

        [Inject]
        public CityBuilderPresenter(
            PlaceBuildingUseCase placeUseCase,
            EconomyService economy,
            SaveLoadService saveLoad,

            ISubscriber<PointerClickedEvent> pointerSub,
            //ISubscriber<PointerHoverEvent> pointerHoverSub,
            ISubscriber<BuildingPlacedEvent> placedSub,
            ISubscriber<BuildingRemovedEvent> removedSub,
            IBuildingPrefabFactory buildingFactory,
            GameConf gameConf,

            GridView gridView,
            HudView hud,
            BuildingInfoPanelView infoPanel,
            IGridRules gridRules)
        {
            _placeUseCase = placeUseCase;
            _economy = economy;
            _saveLoad = saveLoad;

            _pointerSub = pointerSub;
            //_pointerHoverSub = pointerHoverSub;
            _placedSub = placedSub;
            _removedSub = removedSub;

            _buildingFactory = buildingFactory;
            _gameConf =  gameConf;

            _gridView = gridView;
            _hud = hud;
            _infoPanel = infoPanel;
            _gridRules = gridRules;
        }

        
        
        
        public void Start()
        {
            // Инициализация UI
            // var uiDocument = Object.FindObjectOfType<UIDocument>();
            // if (uiDocument != null)
            // {
            //     _hud.Initialize(uiDocument.rootVisualElement);
            //     _infoPanel.Initialize(uiDocument.rootVisualElement);
            // }

            // Подписки на события
            SubscribeToEvents();

            // Автосейв
            /*UniTask.Delay(TimeSpan.FromSeconds(10))
                    .Repeat(async () =>
                    {
                        await _saveLoad.Save();
                    }, this.GetCancellationTokenOnDestroy())
                    .AddTo(_disposables);*/

            // Загрузка состояния
            _ = LoadStateAsync(); // fire-and-forget
        }

        private async UniTask LoadStateAsync()
        {
            await _saveLoad.Load();

            // Восстановление занятых клеток
            foreach (var building in _economy.GetBuildings())
            {
                _occupiedCells.Add(building.Position);
            }
        }

        private void SubscribeToEvents()
        {
            // Клик по карте
            Debug.LogError("=====SubscribeToEvents");
            _pointerSub.Subscribe(OnPointerClicked).AddTo(_disposables);
            
          

            // Постройка здания
            _placedSub.Subscribe(OnBuildingPlaced).AddTo(_disposables);

            // Удаление здания
            _removedSub.Subscribe(OnBuildingRemoved).AddTo(_disposables);
        }

        private void OnPointerClicked(PointerClickedEvent e)
        {
            
            if (!e.Position.HasValue) return;

            var position = e.Position.Value;

            // Режим перемещения
            if (_selectedBuilding != null)
            {
                // TODO: Реализовать MoveBuildingUseCase
                Debug.Log($"Move building to {position}");
                _selectedBuilding = null;
                _infoPanel.Hide();
                return;
            }

            // Обычная постройка
            _ = _placeUseCase.Execute(_selectedType, position, _economy.GetGold());
        }

        private void OnBuildingPlaced(BuildingPlacedEvent e)
        {
            Debug.LogError($"OnBuildingPlaced: {e.Data.Type}");
            var buildsing = _buildingFactory.Create(e.Data.Type, new Vector3(e.Data.Position.X, e.Data.Position.Y));
            Debug.LogError($"Штыефешфеув!!Ж {buildsing}!");
            //var worldPos = _gridView.CellToWorld(e.Data.Position);
            //var go = _prefabFactory.Create(e.Data.Type, worldPos);
            _visuals[e.Data.Position] = buildsing;
            
            _occupiedCells.Add(e.Data.Position);
        }

        private void OnBuildingRemoved(BuildingRemovedEvent e)
        {
            
            if (_visuals.TryGetValue(e.Position, out var go))
            {
                Object.Destroy(go);
                _visuals.Remove(e.Position);
            }
            
            _occupiedCells.Remove(e.Position);
        }

        // Вызывается каждый кадр через R3
        private void UpdateCursorHighlight()
        {
            /*var mousePos = Mouse.current.position.ReadValue();
            var worldPos = Camera.main.ScreenToWorldPoint(mousePos);
            var cellPos = _gridView.WorldToCell(worldPos);

            if (!cellPos.HasValue)
            {
                _gridView.HideHighlight();
                return;
            }

            bool isValid = !_occupiedCells.Contains(cellPos.Value) &&
                           _gridRules.IsWithinBounds(cellPos.Value);

            _gridView.ShowHighlight();
            _gridView.UpdateHighlight(worldPos, isValid);*/
        }

        public void Dispose()
        {
            foreach (var go in _visuals.Values)
                if (go != null) Object.Destroy(go);
            _visuals.Clear();
            
            _disposables?.Dispose();
        }
    }
}