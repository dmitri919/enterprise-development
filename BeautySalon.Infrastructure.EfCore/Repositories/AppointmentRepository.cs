using System.ComponentModel.DataAnnotations;
using System.Data;
using BeautySalon.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.EfCore.Repositories;

/// <summary>
/// Проверяет занятость мастера и сохраняет запись в одной транзакции.
/// </summary>
/// <param name="db">Контекст базы данных салона.</param>
internal sealed class AppointmentRepository(BeautySalonDbContext db)
    : EfRepository<Appointment>(db)
{
    /// <summary>
    /// Исключает пересечение записи с другими сеансами этого мастера.
    /// </summary>
    /// <param name="entity">Новая или изменённая запись.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected override Task SaveEntityAsync(
        Appointment entity,
        CancellationToken ct) =>
        Db.Database.CreateExecutionStrategy().ExecuteAsync(async token =>
        {
            await using var transaction = await Db.Database
                .BeginTransactionAsync(
                    IsolationLevel.ReadCommitted, token);

            var ids = await Db.Database.SqlQuery<int>(
                $"SELECT id AS Value FROM masters WHERE id = {entity.MasterId} FOR UPDATE")
                .ToListAsync(token);

            if (ids.Count == 0)
                throw new ValidationException("Мастер не найден.");

            var duration = await Db.Services
                .Where(s => s.Id == entity.ServiceId)
                .Select(s => (TimeSpan?)s.Duration)
                .SingleOrDefaultAsync(token)
                ?? throw new ValidationException("Услуга не найдена.");

            var start = entity.StartDateTime;

            if (start > DateTime.MaxValue - duration)
            {
                throw new ValidationException(
                    "Недопустимое время окончания записи.");
            }

            var end = start + duration;

            var overlaps = await (
                from a in Db.Appointments
                join s in Db.Services on a.ServiceId equals s.Id
                where a.MasterId == entity.MasterId
                    && a.Id != entity.Id
                    && a.StartDateTime < end
                    && a.StartDateTime.AddMinutes(
                        s.Duration.Hours * 60 +
                        s.Duration.Minutes) > start
                select a.Id).AnyAsync(token);

            if (overlaps)
            {
                throw new ValidationException(
                    "Мастер уже занят в это время.");
            }

            await SaveAsync(token, acceptChanges: false);

            await transaction.CommitAsync(token);

            Db.ChangeTracker.AcceptAllChanges();
        }, ct);
}