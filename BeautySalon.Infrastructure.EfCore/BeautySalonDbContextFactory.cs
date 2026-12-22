using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BeautySalon.Infrastructure.EfCore;

/// <summary>
/// Создает контекст для команд dotnet ef без запуска Aspire.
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
        var options =
            new DbContextOptionsBuilder<BeautySalonDbContext>();

        var connectionString =
            Environment.GetEnvironmentVariable(
                "ConnectionStrings__beautysalon")
            ?? "Server=localhost;Database=beautysalon;";

        options.UseMySQL(connectionString);

        return new BeautySalonDbContext(options.Options);
    }
}