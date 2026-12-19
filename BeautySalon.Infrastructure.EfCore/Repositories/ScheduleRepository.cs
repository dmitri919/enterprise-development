using System.Data;
using BeautySalon.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.EfCore.Repositories;

/// <summary>
/// Проверяет расписание и сохраняет изменения в одной транзакции.
/// </summary>
/// <typeparam name="T">Запись или услуга салона.</typeparam>
/// <param name="db">Контекст базы данных салона.</param>
internal abstract class ScheduleRepository<T>(BeautySalonDbContext db)
    : EfRepository<T>(db) where T : class, IEntity
{
    /// <summary>
    /// Проверяет, что после изменения сеансы мастера не пересекутся.
    /// </summary>
    /// <param name="entity">Сохраняемая сущность.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected abstract Task ValidateScheduleAsync(T entity, CancellationToken ct);

    /// <summary>
    /// Сохраняет изменения после проверки связанных записей.
    /// </summary>
    /// <remarks>
    /// Между проверкой и сохранением другой запрос может занять тот же интервал
    /// или увеличить длительность услуги. Serializable защищает эту проверку
    /// даже при отсутствии записей в выбранном интервале.
    /// </remarks>
    /// <param name="entity">Сохраняемая сущность.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected override Task SaveEntityAsync(T entity, CancellationToken ct) =>
        Db.Database.CreateExecutionStrategy().ExecuteAsync(async token =>
        {
            await using var transaction = await Db.Database
                .BeginTransactionAsync(IsolationLevel.Serializable, token);

            await ValidateScheduleAsync(entity, token);
            await SaveAsync(token, acceptChanges: false);
            await transaction.CommitAsync(token);
            Db.ChangeTracker.AcceptAllChanges();
        }, ct);
}