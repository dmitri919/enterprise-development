using BeautySalon.Application.Services;
using BeautySalon.Contracts.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BeautySalon.Application.Services;

/// <summary>Регистрация служб приложения.</summary>
public static class ApplicationRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IMasterService, MasterService>();
        services.AddScoped<IServiceService, ServiceService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();

        return services;
    }
}