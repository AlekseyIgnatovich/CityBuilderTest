using Application.Services;
using Application.UseCases;
using ContractsInterfaces.DomainGameplay;
using Infrastructure.Adapters;
using VContainer;
using VContainer.Unity;
using MessagePipe;
using Presentation.Gameplay.Presenters;
using Presentation.Input;
using Presentation.Views;
using UnityEngine;
using UseCases.Gameplay;

public class GameplayInstaller : LifetimeScope
{
    [SerializeField] private GameConf _gameConf;
    
    protected override void Configure(IContainerBuilder builder)
    {
        //1. Включаем MessagePipe
        builder.RegisterMessagePipe();

        builder.RegisterInstance(_gameConf).As<GameConf>();
        
        // 4. Правила сетки
        builder.Register<IBuildingPrefabFactory, BuildingFactory>(Lifetime.Singleton);
        builder.Register<IGridRules, GridRulesAdapter>(Lifetime.Singleton);

        // 5. Use Cases
        builder.Register<PlaceBuildingUseCase>(Lifetime.Singleton);
        builder.Register<UpgradeBuildingUseCase>(Lifetime.Singleton);
        builder.Register<MoveBuildingUseCase>(Lifetime.Singleton);
        builder.Register<RemoveBuildingUseCase>(Lifetime.Singleton);

        // 6. Сервисы
        builder.Register<EconomyService>(Lifetime.Singleton);
        builder.Register<SaveLoadService>(Lifetime.Singleton);

        // 7. UI Components (MonoBehaviour в сцене)
        builder.RegisterComponentInHierarchy<GridView>();
        builder.RegisterComponentInHierarchy<HudView>();
        builder.RegisterComponentInHierarchy<BuildingInfoPanelView>();
        builder.RegisterComponentInHierarchy<InputSystemAdapter>();
        
        // 8. EntryPoint
        builder.RegisterEntryPoint<CityBuilderPresenter>(Lifetime.Singleton);
    }
}