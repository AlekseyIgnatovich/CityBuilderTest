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
using System.Linq;
using Application.UseCases;
using Domain.Models;
using Infrastructure.Adapters;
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
        private readonly MoveBuildingUseCase _moveBuildingUseCase;
        private readonly EconomyService _economy;
        private readonly SaveLoadService _saveLoad;
        private readonly OccupiedCellsService _occupiedCells;

        private readonly ISubscriber<PointerClickedEvent> _pointerSub;
        private readonly ISubscriber<PointerHoverEvent> _pointerMoveSub;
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
        private GameObject _selectedVisual;
        private readonly Dictionary<GridPosition, GameObject> _visuals = new();
        
        [Inject]
        public CityBuilderPresenter(
            PlaceBuildingUseCase placeUseCase,
            MoveBuildingUseCase moveBuildingUseCase,
            EconomyService economy,
            SaveLoadService saveLoad,
            OccupiedCellsService occupiedCells,

            ISubscriber<PointerClickedEvent> pointerSub,
            ISubscriber<PointerHoverEvent> pointerMoveSub,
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
            _moveBuildingUseCase = moveBuildingUseCase;
            _economy = economy;
            _saveLoad = saveLoad;
            _occupiedCells = occupiedCells;

            _pointerSub = pointerSub;
            _pointerMoveSub = pointerMoveSub;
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
            _pointerSub.Subscribe(OnPointerClicked).AddTo(_disposables);
            _pointerMoveSub.Subscribe(OnPointerMoved);
            _placedSub.Subscribe(OnBuildingPlaced).AddTo(_disposables);
            _removedSub.Subscribe(OnBuildingRemoved).AddTo(_disposables);

            // Автосейв
            // UniTask.Delay(TimeSpan.FromSeconds(10))
            //         .Repeat(async () =>
            //         {
            //             await _saveLoad.Save();
            //         }, this.GetCancellationTokenOnDestroy())
            //         .AddTo(_disposables);

            // Загрузка состояния
            _ = LoadStateAsync();
        }

        private async UniTask LoadStateAsync()
        {
            await _saveLoad.Load();

            // Восстановление занятых клеток
            foreach (var building in _economy.GetBuildings())
            {
                _occupiedCells.OccupiedCells.Add(building.Position);
            }
        }

        private void OnPointerMoved(PointerHoverEvent e)
        {
            if (_selectedBuilding != null)
            {
                _selectedVisual.transform.position = new Vector3(e.MousePosition.Value.x, e.MousePosition.Value.y, _selectedVisual.transform.position.z);
            }
        }
        
        private void OnPointerClicked(PointerClickedEvent e)
        {
            if (!e.Position.HasValue) return;

            var position = e.Position.Value;
            if (_selectedBuilding == null && _visuals.ContainsKey(position) && !e.up)
            {
                var data = _economy.GetBuildings().FirstOrDefault(b => b.Position == position);
                EnterMoveMode(data, _visuals[position]);
                return;
            }
            
            // Режим перемещения
            if (_selectedBuilding != null)
            {
                if (e.up)
                {
                    if (_moveBuildingUseCase.Execute(_selectedBuilding, position, _occupiedCells.OccupiedCells))
                    {
                        Debug.LogError($"+++++++++++++++Move building to {position}");
                        _selectedVisual.transform.position = new Vector3(_selectedBuilding.Position.X, _selectedBuilding.Position.Y, _selectedVisual.transform.position.z);
                    }
                    else
                    {
                        Debug.LogError($"+++++++++++++++RESET building to {position}");
                        // _selectedVisual.transform.position = new Vector3(position.X, position.Y, _selectedVisual.transform.position.z);
                        _selectedVisual.transform.position = new Vector3(_selectedBuilding.Position.X, _selectedBuilding.Position.Y, _selectedVisual.transform.position.z);
                    }

                    _selectedBuilding = null;

//                _infoPanel.Hide();
                }

                return;
            }

            // Обычная постройка
            if(!e.up)
                _ = _placeUseCase.Execute(_selectedType, position, _economy.GetGold());
        }
        
        private void EnterMoveMode(BuildingData data, GameObject visual)
        {
            //_selectedBuildingData = data;
            _selectedVisual = visual;
            _selectedBuilding = data;
            Debug.LogError($"Enter move mode: {data.Type} at {data.Position}");
        }

        private void ExitMoveMode()
        {
            _selectedVisual = null;
            _selectedBuilding = null;
            // _selectedBuildingData = null;
            // _selectedVisual = null;
            // _ghostView.Hide();
            Debug.LogError("Exit move mode");
        }
        
        
        private void OnBuildingPlaced(BuildingPlacedEvent e)
        {
            Debug.LogError($"OnBuildingPlaced: {e.Data.Type}");
            var buildsing = _buildingFactory.Create(e.Data.Type, new Vector3(e.Data.Position.X, e.Data.Position.Y));
            Debug.LogError($"Штыефешфеув!!Ж {buildsing}!");
            //var worldPos = _gridView.CellToWorld(e.Data.Position);
            //var go = _prefabFactory.Create(e.Data.Type, worldPos);
            _visuals[e.Data.Position] = buildsing;
            
            _occupiedCells.OccupiedCells.Add(e.Data.Position);
        }

        private void OnBuildingRemoved(BuildingRemovedEvent e)
        {
            if (_visuals.TryGetValue(e.Position, out var go))
            {
                Object.Destroy(go);
                _visuals.Remove(e.Position);
            }
            
            _occupiedCells.OccupiedCells.Remove(e.Position);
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