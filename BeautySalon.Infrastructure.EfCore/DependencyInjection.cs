using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using BeautySalon.Infrastructure.EfCore.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace BeautySalon.Infrastructure.EfCore;

/// <summary>
/// Регистрирует репозитории EF Core для работы с MySQL.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Добавляет репозитории на время обработки HTTP-запроса.
    /// </summary>
    /// <param name="services">Коллекция служб приложения.</param>
    /// <returns>Коллекция с зарегистрированными репозиториями.</returns>
    public static IServiceCollection AddEfCoreInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<IAsyncRepository<Client>,
            EfRepository<Client>>();

        services.AddScoped<IAsyncRepository<Master>,
            MasterRepository>();

        services.AddScoped<IAsyncRepository<Service>,
            EfRepository<Service>>();

        services.AddScoped<IAsyncRepository<Appointment>,
            AppointmentRepository>();

        services.AddScoped<ISalonQueries, SalonQueries>();

        return services;
    }
}