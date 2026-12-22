using System.ComponentModel.DataAnnotations;
using BeautySalon.Domain.Exceptions;
using BeautySalon.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.EfCore.Repositories;

/// <summary>
/// Проверяет занятость мастера и сохраняет запись в одной транзакции.
/// </summary>
/// <param name="db">Контекст базы данных салона.</param>
internal sealed class AppointmentRepository(BeautySalonDbContext db)
    : ScheduleRepository<Appointment>(db)
{
    /// <summary>
    /// Исключает пересечение записи с другими сеансами этого мастера.
    /// </summary>
    /// <param name="entity">Новая или измененная запись.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected override async Task ValidateScheduleAsync(
        Appointment entity,
        CancellationToken ct)
    {
        if (!await Db.Masters.AnyAsync(m => m.Id == entity.MasterId, ct))
            throw new ValidationException("Мастер не найден.");

        var duration = await Db.Services
            .Where(s => s.Id == entity.ServiceId)
            .Select(s => (TimeSpan?)s.Duration)
            .SingleOrDefaultAsync(ct)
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
                  && BeautySalonDbContext.AddTime(
                      a.StartDateTime,
                      s.Duration) > start
            select a.Id)
            .AnyAsync(ct);

        if (overlaps)
        {
            throw new ConflictException(
                "Мастер уже занят в это время.");
        }
    }
}