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
    /// <summary>
    /// Запрос мастеров и их специализаций без отслеживания изменений.
    /// </summary>
    private IQueryable<Master> Masters => db.Masters.AsNoTracking().Include(m => m.Specializations);

    /// <summary>
    /// Проверяет, есть ли записи у клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> HasClientAppointmentsAsync(int clientId, CancellationToken ct) =>
        db.Appointments.AnyAsync(a => a.ClientId == clientId, ct);

    /// <summary>
    /// Проверяет, есть ли записи к мастеру.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> HasMasterAppointmentsAsync(int masterId, CancellationToken ct) =>
        db.Appointments.AnyAsync(a => a.MasterId == masterId, ct);

    /// <summary>
    /// Проверяет, есть ли записи на услугу.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> HasServiceAppointmentsAsync(int serviceId, CancellationToken ct) =>
        db.Appointments.AnyAsync(a => a.ServiceId == serviceId, ct);

    /// <summary>
    /// Проверяет, принадлежит ли номер паспорта другому мастеру.
    /// </summary>
    /// <param name="passportNumber">Серия и номер паспорта.</param>
    /// <param name="exceptMasterId">Текущий мастер при изменении или null при создании.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> IsPassportTakenAsync(
        string passportNumber, int? exceptMasterId, CancellationToken ct) =>
        db.Masters.AnyAsync(m =>
            m.PassportNumber == passportNumber && m.Id != exceptMasterId, ct);

    /// <summary>
    /// Дополняет записи именами клиентов и мастеров, а также сведениями об услугах.
    /// </summary>
    /// <param name="appointments">Исходный запрос записей на приём.</param>
    private IQueryable<AppointmentDetails> WithDetails(IQueryable<Appointment> appointments) =>
        from a in appointments.AsNoTracking()
        join client in db.Clients on a.ClientId equals client.Id
        join master in db.Masters on a.MasterId equals master.Id
        join service in db.Services on a.ServiceId equals service.Id
        select new AppointmentDetails(a, client.FullName, master.FullName, service);

    /// <summary>
    /// Возвращает записи салона по возрастанию идентификатора.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<AppointmentDetails>> GetAppointmentsAsync(CancellationToken ct) =>
        WithDetails(db.Appointments.OrderBy(a => a.Id)).ToListAsync(ct);

    /// <summary>
    /// Находит запись с данными клиента, мастера и услуги.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<AppointmentDetails?> GetAppointmentAsync(int id, CancellationToken ct) =>
        WithDetails(db.Appointments.Where(a => a.Id == id)).SingleOrDefaultAsync(ct);

    /// <summary>
    /// Возвращает записи клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<AppointmentDetails>> ForClientAsync(int clientId, CancellationToken ct) =>
        WithDetails(db.Appointments.Where(a => a.ClientId == clientId)
            .OrderBy(a => a.StartDateTime).ThenBy(a => a.Id)).ToListAsync(ct);

    /// <summary>
    /// Возвращает записи мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<AppointmentDetails>> ForMasterAsync(int masterId, CancellationToken ct) =>
        WithDetails(db.Appointments.Where(a => a.MasterId == masterId)
            .OrderBy(a => a.StartDateTime).ThenBy(a => a.Id)).ToListAsync(ct);

    /// <summary>
    /// Возвращает записи на услугу.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<AppointmentDetails>> ForServiceAsync(int serviceId, CancellationToken ct) =>
        WithDetails(db.Appointments.Where(a => a.ServiceId == serviceId)
            .OrderBy(a => a.StartDateTime).ThenBy(a => a.Id)).ToListAsync(ct);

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
    /// <returns>Список свободных интервалов между приёмами.</returns>
    public async Task<List<FreeSlot>> FreeSlotsAsync(
        int masterId,
        DateOnly date,
        CancellationToken ct)
    {
        var start = date.ToDateTime(TimeOnly.MinValue);
        var end = date.ToDateTime(TimeOnly.MaxValue);

        var visits = await (
            from a in db.Appointments
            join s in db.Services on a.ServiceId equals s.Id
            where a.MasterId == masterId
                  && a.StartDateTime >= start
                  && a.StartDateTime <= end
            orderby a.StartDateTime
            select new
            {
                Start = a.StartDateTime,
                s.Duration
            })
            .ToListAsync(ct);

        var result = new List<FreeSlot>();

        DateTime? busyUntil = null;

        foreach (var visit in visits)
        {
            if (busyUntil is DateTime previous &&
                previous < visit.Start)
            {
                result.Add(new FreeSlot(
                    previous,
                    visit.Start,
                    (int)(visit.Start - previous).TotalMinutes));
            }

            var finish = visit.Start + visit.Duration;

            if (busyUntil is null || finish > busyUntil)
            {
                busyUntil = finish;
            }
        }

        return result;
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
        DateTime start, DateTime until, CancellationToken ct)
    {
        var counts = db.Appointments
            .Where(a => a.StartDateTime >= start && a.StartDateTime < until)
            .GroupBy(a => a.ClientId)
            .Where(g => g.Count() > 1)
            .Select(g => new { ClientId = g.Key, Count = g.Count() });

        return (
            from visits in counts
            join client in db.Clients on visits.ClientId equals client.Id
            orderby client.Id
            select new RepeatClientStats(
                client.Id,
                client.FullName,
                visits.Count,
                visits.Count - 1,
                counts.Sum(c => c.Count - 1)))
            .ToListAsync(ct);
    }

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
