using BeautySalon.Domain.Data;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using BeautySalon.Infrastructure.InMemory.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace BeautySalon.Infrastructure.InMemory;

/// <summary>
/// Регистрирует репозитории для хранения данных салона в памяти.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Подключает репозитории с начальными данными салона.
    /// </summary>
    /// <param name="services">Коллекция служб приложения.</param>
    /// <returns>
    /// Коллекция служб с зарегистрированными репозиториями.
    /// </returns>
    public static IServiceCollection AddInMemoryInfrastructure(
        this IServiceCollection services)
    {
        services.AddSingleton<IRepository<Client>>(_ =>
            new InMemoryRepository<Client>(DataSeed.Clients));

        services.AddSingleton<IRepository<Master>>(_ =>
            new InMemoryMasterRepository(
                DataSeed.Masters,
                DataSeed.Specializations));

        services.AddSingleton<IRepository<Service>>(_ =>
            new InMemoryRepository<Service>(DataSeed.Services));

        services.AddSingleton<IRepository<Appointment>>(_ =>
            new InMemoryRepository<Appointment>(
                DataSeed.Appointments));

        return services;
    }
}