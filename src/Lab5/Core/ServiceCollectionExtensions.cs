using Core.Services.Bills;
using Core.Services.Sessions;
using Inbound.ServicesContracts;
using Microsoft.Extensions.DependencyInjection;

namespace Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddScoped<BillService>();
        services.AddScoped<SessionService>();
        services.AddScoped<IBillUseCaseService, BillUseCaseService>();
        services.AddScoped<ISessionUseCaseService, SessionUseCaseService>();
        return services;
    }
}