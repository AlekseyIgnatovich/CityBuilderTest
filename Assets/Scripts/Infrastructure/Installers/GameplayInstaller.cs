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
        builder.RegisterMessagePipe();

        builder.RegisterInstance(_gameConf).As<GameConf>();
        
        builder.Register<IBuildingPrefabFactory, BuildingFactory>(Lifetime.Singleton);
        builder.Register<IGridRules, GridRulesAdapter>(Lifetime.Singleton);

        
      

        // builder.Register<EconomyService>(Lifetime.Singleton);
        builder.Register<SaveLoadService>(Lifetime.Singleton);
        builder.Register<OccupiedCellsService>(Lifetime.Singleton);

        builder.RegisterComponentInHierarchy<GridView>();
        builder.RegisterComponentInHierarchy<HudView>();
        builder.RegisterComponentInHierarchy<BuildingInfoPanelView>();
        builder.RegisterComponentInHierarchy<InputSystemAdapter>();
        

        
        builder.Register<PlaceBuildingUseCase>(Lifetime.Singleton);
        builder.Register<UpgradeBuildingUseCase>(Lifetime.Singleton);
        builder.Register<MoveBuildingUseCase>(Lifetime.Singleton);
        builder.Register<RemoveBuildingUseCase>(Lifetime.Singleton);
        
        
        
        builder.RegisterEntryPoint<EconomyService>(Lifetime.Singleton).As<EconomyService>();;
        builder.RegisterEntryPoint<CityBuilderPresenter>(Lifetime.Singleton);
        
        //builder.();
    }
}