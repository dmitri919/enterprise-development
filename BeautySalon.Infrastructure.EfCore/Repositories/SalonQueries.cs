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
    /// Возвращает расписание мастера на выбранный день.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="date">Дата посещения.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<(DateTime Start, TimeSpan Duration)>> ScheduleAsync(
        int masterId, DateOnly date, CancellationToken ct)
    {
        var start = date.ToDateTime(TimeOnly.MinValue);
        var end = date.ToDateTime(new TimeOnly(23, 59, 59, 999, 999));
        return (from a in db.Appointments
                join s in db.Services on a.ServiceId equals s.Id
                where a.MasterId == masterId && a.StartDateTime >= start && a.StartDateTime <= end
                orderby a.StartDateTime
                select new ValueTuple<DateTime, TimeSpan>(a.StartDateTime, s.Duration))
            .ToListAsync(ct);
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
    public Task<List<(int Id, string Name, int Count)>> RepeatClientsAsync(
        DateTime start, DateTime until, CancellationToken ct) =>
        (from a in db.Appointments
         join c in db.Clients on a.ClientId equals c.Id
         where a.StartDateTime >= start && a.StartDateTime < until
         group a by new { c.Id, c.FullName } into visits
         where visits.Count() > 1
         orderby visits.Key.Id
         select new ValueTuple<int, string, int>(visits.Key.Id, visits.Key.FullName, visits.Count()))
        .ToListAsync(ct);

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
