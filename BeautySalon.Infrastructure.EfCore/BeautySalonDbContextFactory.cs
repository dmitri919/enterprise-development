using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BeautySalon.Infrastructure.EfCore;

/// <summary>
/// Создаёт контекст для команд dotnet ef без запуска Aspire.
/// </summary>
public sealed class BeautySalonDbContextFactory
    : IDesignTimeDbContextFactory<BeautySalonDbContext>
{
    /// <summary>
    /// Настраивает провайдер MySQL для создания миграций.
    /// </summary>
    /// <param name="args">Аргументы командной строки.</param>
    /// <returns>Контекст базы данных салона.</returns>
    public BeautySalonDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<BeautySalonDbContext>();

        options.UseMySql(new MySqlServerVersion(new Version(8, 4, 0)));

        return new BeautySalonDbContext(options.Options);
    }
}