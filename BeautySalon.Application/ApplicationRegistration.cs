using BeautySalon.Application.Services;
using BeautySalon.Contracts.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BeautySalon.Application;

/// <summary>
/// Регистрирует службы приложения.
/// </summary>
public static class ApplicationRegistration
{
    /// <summary>
    /// Добавляет службы салона и источник текущего времени
    /// в контейнер зависимостей.
    /// </summary>
    /// <param name="services">Коллекция зависимостей.</param>
    /// <returns>Коллекция зарегистрированных зависимостей.</returns>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IMasterService, MasterService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();

        return services;
    }
}