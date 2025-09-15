using Application.Services;
using Application.UseCases;
using ContractsInterfaces.DomainGameplay;
using Infrastructure.Adapters;
using VContainer;
using VContainer.Unity;
using MessagePipe;
using Presentation.Views;
using UseCases.Gameplay;


public class GameplayInstaller : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        //1. Включаем MessagePipe
        builder.RegisterMessagePipe();

        // builder.Register<CostFactory>(Lifetime.Singleton);

        
        // 4. Правила сетки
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
        //builder.RegisterEntryPoint<CityBuilderPresenter>(Lifetime.Singleton);
    }
}