using Infrastructure.InMemory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Outbound.Models;
using Outbound.RepositoriesContracts;

namespace Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IBillRepository, InMemoryBillRepository>();
        services.AddSingleton<IOperationsRepository, InMemoryOperationsRepository>();
        services.AddSingleton<ISessionRepository, InMemorySessionRepository>();
        services.AddSingleton<ISystemPasswordManager>(_ => new SystemPasswordManager(
                configuration["SystemPassword"] ?? "admin"));
        return services;
    }
}