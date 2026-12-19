using System.ComponentModel.DataAnnotations;
using BeautySalon.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.EfCore.Repositories;

/// <summary>
/// Сохраняет услуги с учётом уже назначенных сеансов.
/// </summary>
/// <param name="db">Контекст базы данных салона.</param>
internal sealed class CatalogRepository(BeautySalonDbContext db)
    : ScheduleRepository<Service>(db)
{
    /// <summary>
    /// Запрещает увеличение длительности, если сеанс займёт время следующей записи.
    /// </summary>
    /// <param name="entity">Услуга с новой длительностью.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected override async Task ValidateScheduleAsync(
        Service entity, CancellationToken ct)
    {
        if (entity.Id == 0)
            return;

        var previous = await Db.Services
            .Where(s => s.Id == entity.Id)
            .Select(s => (TimeSpan?)s.Duration)
            .SingleOrDefaultAsync(ct);

        if (previous is null || entity.Duration <= previous.Value)
            return;

        var minutes = entity.Duration.TotalMinutes;
        var overlaps = await Db.Appointments.AnyAsync(a =>
            a.ServiceId == entity.Id &&
            Db.Appointments.Any(next =>
                next.MasterId == a.MasterId &&
                next.StartDateTime > a.StartDateTime &&
                next.StartDateTime < a.StartDateTime.AddMinutes(minutes)), ct);

        if (overlaps)
            throw new ValidationException(
                "Увеличение длительности услуги приведёт к пересечению записей.");
    }
}
~~~