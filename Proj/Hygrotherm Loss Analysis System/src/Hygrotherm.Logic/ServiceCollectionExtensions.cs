using Hygrotherm.DAL;
using Hygrotherm.DAL.Brokers;
using Hygrotherm.DAL.Interfaces;
using Hygrotherm.DAL.Seed;
using Hygrotherm.Logic.Interfaces;
using Hygrotherm.Logic.Services;
using Hygrotherm.Logic.Services.ReportParts;
using Microsoft.Extensions.DependencyInjection;

namespace Hygrotherm.Logic;

public static class ServiceCollectionExtensions
{
    /// <summary>Rejestruje warstwę danych i logikę biznesową w kontenerze DI.</summary>
    public static IServiceCollection AddHygrothermCore(this IServiceCollection services, int seedDays = SampleData.DefaultDays)
    {
        // DAL
        services.AddSingleton<IBuildingDataBrokerFactory>(_ => new BuildingDataBrokerFactory(seedDays));
        services.AddSingleton<ISensorDataBroker>(_ => new DroneSensorBroker(droneId: SampleData.Drones[0].Id));
        services.AddSingleton<IDataManager, DataManager>();

        // Logic
        services.AddSingleton<IStatisticsService, StatisticsService>();
        services.AddSingleton<IMoldRiskService, MoldRiskService>();
        services.AddSingleton<ILossEstimationService, LossEstimationService>();
        services.AddSingleton<IRecommendationService, RecommendationService>();
        services.AddSingleton<IAnalysisPartBuilder, StatisticsPartBuilder>();
        services.AddSingleton<IAnalysisPartBuilder, ExtremesPartBuilder>();
        services.AddSingleton<IAnalysisPartBuilder, ChartsPartBuilder>();
        services.AddSingleton<IAnalysisPartBuilder, MoldRiskPartBuilder>();
        services.AddSingleton<IAnalysisPartBuilder, LossesPartBuilder>();
        services.AddSingleton<IAnalysisService, AnalysisService>();
        services.AddSingleton<IManager, Manager>();
        return services;
    }
}
