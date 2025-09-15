using UnityEngine;
using VContainer;
using MessagePipe;
using Application.Events;
using R3;
using System;
using Application.Services;
using Presentation.Views;
using UseCases.Gameplay;
using VContainer.Unity;

public class CityBuilderPresenter : IStartable, IDisposable
{
    [Inject] private PlaceBuildingUseCase _placeUseCase;
    [Inject] private EconomyService _economy;
    [Inject] private SaveLoadService _saveLoad;

    // Подписчики
    private readonly ISubscriber<BuildingPlacedEvent> _placedSub;
    private readonly ISubscriber<GoldUpdatedEvent> _goldSub;

    // Для отмены подписок
    private readonly CompositeDisposable _disposables = new();

    // UI
    private HudView _hud;
    private BuildingInfoPanelView _infoPanel;

    public CityBuilderPresenter(
        ISubscriber<BuildingPlacedEvent> placedSub,
        ISubscriber<GoldUpdatedEvent> goldSub,
        HudView hud,
        BuildingInfoPanelView infoPanel)
    {
        _placedSub = placedSub;
        _goldSub = goldSub;
        _hud = hud;
        _infoPanel = infoPanel;
    }

    public void Start()
    {
        // 🔥 Ручная подписка
        _placedSub.Subscribe(OnBuildingPlaced).AddTo(_disposables);
        _goldSub.Subscribe(OnGoldUpdated).AddTo(_disposables);

        Debug.Log("✅ Presenter запущен, подписки активны");
    }

    private void OnBuildingPlaced(BuildingPlacedEvent e)
    {
        Debug.Log($"🏗️ Здание построено: {e.Data.Type} на позиции {e.Data.Position}");
        // Здесь создай визуальное здание, если нужно
    }

    private void OnGoldUpdated(GoldUpdatedEvent e)
    {
        _hud?.UpdateGold(e.NewAmount); // предположим, есть метод UpdateGold
    }

    public void Dispose()
    {
        _disposables?.Dispose();
    }
}