using BeautySalon.Domain.Analytics;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.EfCore.Repositories;

/// <summary>
/// Выполняет выборки салона на стороне MySQL.
/// </summary>
/// <param name="db">Контекст текущего запроса.</param>
internal sealed class SalonQueries(BeautySalonDbContext db) : ISalonQueries
{
    private IQueryable<Master> Masters => db.Masters.AsNoTracking().Include(m => m.Specializations);

    /// <summary>
    /// Возвращает записи клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Appointment>> ForClientAsync(int clientId, CancellationToken ct) =>
        db.Appointments.AsNoTracking().Where(a => a.ClientId == clientId)
            .OrderBy(a => a.StartDateTime).ToListAsync(ct);

    /// <summary>
    /// Возвращает записи мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Appointment>> ForMasterAsync(int masterId, CancellationToken ct) =>
        db.Appointments.AsNoTracking().Where(a => a.MasterId == masterId)
            .OrderBy(a => a.StartDateTime).ToListAsync(ct);

    /// <summary>
    /// Возвращает записи на услугу.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Appointment>> ForServiceAsync(int serviceId, CancellationToken ct) =>
        db.Appointments.AsNoTracking().Where(a => a.ServiceId == serviceId)
            .OrderBy(a => a.StartDateTime).ToListAsync(ct);

    /// <summary>
    /// Находит мастеров клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Master>> MastersForClientAsync(int clientId, CancellationToken ct) =>
        Masters.Where(m => db.Appointments.Any(a => a.MasterId == m.Id && a.ClientId == clientId))
            .OrderBy(m => m.Id).ToListAsync(ct);

    /// <summary>
    /// Находит клиентов мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Client>> ClientsForMasterAsync(int masterId, CancellationToken ct) =>
        db.Clients.AsNoTracking()
            .Where(c => db.Appointments.Any(a => a.ClientId == c.Id && a.MasterId == masterId))
            .OrderBy(c => c.Id).ToListAsync(ct);

    /// <summary>
    /// Находит мастеров с заданным минимальным стажем.
    /// </summary>
    /// <param name="years">Минимальный стаж в годах.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Master>> ExperiencedMastersAsync(int years, CancellationToken ct) =>
        Masters.Where(m => m.ExperienceYears >= years)
            .OrderByDescending(m => m.ExperienceYears).ThenBy(m => m.Id).ToListAsync(ct);

    /// <summary>
    /// Возвращает свободные интервалы между записями мастера за день.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="date">Дата посещения.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<FreeSlot>> FreeSlotsAsync(
        int masterId, DateOnly date, CancellationToken ct)
    {
        var start = date.ToDateTime(TimeOnly.MinValue);
        var end = date.ToDateTime(new TimeOnly(23, 59, 59, 999, 999));

        // Время освобождения зависит от всех предыдущих сеансов, включая пересекающиеся.
        return db.Database.SqlQuery<FreeSlot>($"""
            SELECT BusyUntil AS StartsAt, NextStart AS EndsAt,
                   TIMESTAMPDIFF(MINUTE, BusyUntil, NextStart) AS DurationMinutes
            FROM (
                SELECT a.start_date_time AS NextStart,
                       MAX(ADDTIME(a.start_date_time, s.duration)) OVER (
                           ORDER BY a.start_date_time
                           ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING
                       ) AS BusyUntil
                FROM appointments AS a
                JOIN services AS s ON s.id = a.service_id
                WHERE a.master_id = {masterId}
                  AND a.start_date_time BETWEEN {start} AND {end}
            ) AS schedule
            WHERE BusyUntil < NextStart
            ORDER BY NextStart
            """).ToListAsync(ct);
    }

    /// <summary>
    /// Возвращает самые востребованные услуги.
    /// </summary>
    /// <param name="limit">Количество услуг.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<(int Id, string Name, int Count)>> PopularServicesAsync(
        int limit, CancellationToken ct) =>
        (from a in db.Appointments
         join s in db.Services on a.ServiceId equals s.Id
         group a by new { s.Id, s.Name } into visits
         orderby visits.Count() descending, visits.Key.Id
         select new ValueTuple<int, string, int>(visits.Key.Id, visits.Key.Name, visits.Count()))
        .Take(limit).ToListAsync(ct);

    /// <summary>
    /// Возвращает клиентов с повторными записями в полуоткрытом интервале.
    /// </summary>
    /// <param name="start">Начало периода включительно.</param>
    /// <param name="until">Конец периода исключительно.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<RepeatClientStats>> RepeatClientsAsync(
        DateTime start, DateTime until, CancellationToken ct) =>
        db.Database.SqlQuery<RepeatClientStats>($"""
            SELECT c.id AS ClientId, c.full_name AS FullName,
                   COUNT(*) AS AppointmentsCount,
                   COUNT(*) - 1 AS RepeatCount,
                   SUM(COUNT(*) - 1) OVER () AS TotalRepeats
            FROM appointments AS a
            JOIN clients AS c ON c.id = a.client_id
            WHERE a.start_date_time >= {start} AND a.start_date_time < {until}
            GROUP BY c.id, c.full_name
            HAVING COUNT(*) > 1
            ORDER BY c.id
            """).ToListAsync(ct);

    /// <summary>
    /// Находит клиентов нескольких мастеров по возрастанию даты рождения.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Client>> MultipleMastersAsync(CancellationToken ct) =>
        db.Clients.AsNoTracking()
            .Where(c => db.Appointments.Where(a => a.ClientId == c.Id)
                .Select(a => a.MasterId).Distinct().Count() > 1)
            .OrderBy(c => c.BirthDate).ThenBy(c => c.Id).ToListAsync(ct);
}
