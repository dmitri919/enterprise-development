using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using BeautySalon.Infrastructure.InMemory.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace BeautySalon.Infrastructure.InMemory;

/// <summary>
/// Регистрация in-memory хранилища с засидкой из DataSeed.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInMemoryInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IRepository<Client>>(_ =>
            new InMemoryRepository<Client>(DataSeed.Clients.Select(c => c.Clone())));

        services.AddSingleton<IRepository<Master>>(_ =>
            new InMemoryRepository<Master>(DataSeed.Masters.Select(m => m.Clone())));

        services.AddSingleton<IRepository<Service>>(_ =>
            new InMemoryRepository<Service>(DataSeed.Services.Select(s => s.Clone())));

        services.AddSingleton<IRepository<Appointment>>(_ =>
            new InMemoryRepository<Appointment>(DataSeed.Appointments.Select(a => a.Clone())));

        return services;
    }
}