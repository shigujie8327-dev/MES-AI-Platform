using MES.Application.Interfaces;
using MES.Infrastructure.Repositories;
using MES.Infrastructure.Services;
using MES.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MES.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMesRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddSingleton<IOeeCalculationService, OeeCalculationService>();
        return services;
    }
}
