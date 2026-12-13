using Hygrotherm.DAL;
using Hygrotherm.DAL.Brokers;
using Hygrotherm.DAL.Database.Seed;
using Hygrotherm.Logic.Analysis;
using Hygrotherm.Logic.Statistics;
using Hygrotherm.Logic.Analysis.Parts;
using Microsoft.Extensions.DependencyInjection;

namespace Hygrotherm.Logic;

public static class ServiceCollectionExtensions
{
    // Rejestruje warstwę danych i logikę biznesową w kontenerze DI.
    public static IServiceCollection AddHygrothermCore(this IServiceCollection services, int seedDays = SampleData.DefaultDays)
    {
        // DAL: wszyscy brokerzy (dron, lokalna baza, zewnętrzna baza); DataManager dostaje ich listę
        services.AddSingleton<IBroker>(_ => new DroneBroker(droneId: SampleData.Drones[0].Id));
        services.AddSingleton<IBroker>(_ => new LocalDbBroker(seedDays));
        services.AddSingleton<IBroker, ExternalDbBroker>();
        services.AddSingleton<IDataManager, DataManager>();

        // Logic
        services.AddSingleton<StatisticsService>();
        services.AddSingleton<IAnalysisPartBuilder, StatisticsPartBuilder>();
        services.AddSingleton<IAnalysisPartBuilder, ExtremesPartBuilder>();
        services.AddSingleton<IAnalysisPartBuilder, ChartsPartBuilder>();
        services.AddSingleton<IAnalysisPartBuilder, MoldRiskPartBuilder>();
        services.AddSingleton<IAnalysisPartBuilder, LossesPartBuilder>();
        services.AddSingleton<AnalysisService>();
        services.AddSingleton<IManager, Manager>();
        return services;
    }
}
