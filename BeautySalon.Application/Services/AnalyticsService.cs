using System.ComponentModel.DataAnnotations;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Analytics;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>
/// Выполняет аналитические запросы по данным салона красоты.
/// </summary>
/// <param name="masterRepository">Репозиторий мастеров.</param>
/// <param name="clientRepository">Репозиторий клиентов.</param>
/// <param name="serviceRepository">Репозиторий услуг.</param>
/// <param name="appointmentRepository">Репозиторий записей.</param>
/// <param name="timeProvider">Источник текущей даты и времени.</param>
/// <param name="logger">Журнал операций.</param>
public sealed class AnalyticsService(
    IRepository<Master> masterRepository,
    IRepository<Client> clientRepository,
    IRepository<Service> serviceRepository,
    IRepository<Appointment> appointmentRepository,
    TimeProvider timeProvider,
    ILogger<AnalyticsService> logger) : IAnalyticsService
{
    private const int MinExperienceYears = 5;
    private const int TopServicesCount = 5;

    /// <summary>
    /// Возвращает мастеров со стажем работы не менее пяти лет.
    /// </summary>
    public IReadOnlyList<MasterDto> GetExperiencedMasters()
    {
        var result = masterRepository.GetAll()
            .Where(m => m.ExperienceYears >= MinExperienceYears)
            .OrderByDescending(m => m.ExperienceYears)
            .Select(m => m.ToDto())
            .ToList();

        logger.LogInformation(
            "Найдено {Count} мастеров со стажем от {Min} лет",
            result.Count, MinExperienceYears);

        return result;
    }

    /// <summary>
    /// Возвращает свободные интервалы между записями мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="date">Дата посещения.</param>
    public IReadOnlyList<FreeSlotDto>? GetFreeSlots(
        int masterId,
        DateOnly date)
    {
        if (masterRepository.GetById(masterId) is null)
        {
            logger.LogWarning(
                "Мастер {MasterId} не найден", masterId);

            return null;
        }

        var servicesById = serviceRepository.GetAll()
            .ToDictionary(s => s.Id);

        var scheduled = appointmentRepository.GetAll()
            .Where(a => a.MasterId == masterId &&
                DateOnly.FromDateTime(a.StartDateTime) == date)
            .Select(a =>
            {
                if (!servicesById.TryGetValue(
                        a.ServiceId, out var service))
                {
                    throw new ValidationException(
                        "Не удалось определить длительность записи");
                }

                return new
                {
                    Start = a.StartDateTime,
                    End = a.StartDateTime + service.Duration
                };
            })
            .OrderBy(a => a.Start)
            .ToList();

        var slots = scheduled
            .Zip(scheduled.Skip(1), (current, next) => new
            {
                Start = current.End,
                End = next.Start
            })
            .Where(gap => gap.End > gap.Start)
            .Select(gap => new FreeSlotDto(
                gap.Start,
                gap.End,
                (int)(gap.End - gap.Start).TotalMinutes))
            .ToList();

        logger.LogInformation(
            "У мастера {MasterId} на {Date} найдено {Count} окон",
            masterId, date, slots.Count);

        return slots;
    }

    /// <summary>
    /// Возвращает пять наиболее популярных услуг салона.
    /// </summary>
    public IReadOnlyList<PopularServiceDto> GetTopPopularServices()
    {
        var appointments = appointmentRepository.GetAll();
        var services = serviceRepository.GetAll();

        var top = appointments
            .GroupBy(a => a.ServiceId)
            .Join(
                services,
                group => group.Key,
                service => service.Id,
                (group, service) => new PopularServiceDto(
                    service.Id,
                    service.Name,
                    group.Count()))
            .OrderByDescending(s => s.AppointmentCount)
            .ThenBy(s => s.ServiceId)
            .Take(TopServicesCount)
            .ToList();

        logger.LogInformation(
            "Получено {Count} популярных услуг", top.Count);

        return top;
    }

    /// <summary>
    /// Подсчитывает повторные записи клиентов за последний месяц.
    /// </summary>
    public RepeatAppointmentsReportDto GetRepeatAppointmentsReport()
    {
        var today = timeProvider.GetLocalNow().Date;
        var from = today.AddMonths(-1);
        var toExclusive = today.AddDays(1);

        var appointments = appointmentRepository.GetAll();

        var clientsById = clientRepository.GetAll()
            .ToDictionary(c => c.Id);

        var stats = appointments
            .Where(a => a.StartDateTime >= from &&
                        a.StartDateTime < toExclusive)
            .GroupBy(a => a.ClientId)
            .Where(group => group.Count() > 1)
            .Select(group => new ClientRepeatStatsDto(
                group.Key,
                clientsById[group.Key].FullName,
                group.Count(),
                group.Count() - 1))
            .OrderBy(c => c.ClientId)
            .ToList();

        var report = new RepeatAppointmentsReportDto(
            stats.Sum(c => c.RepeatAppointmentsCount),
            stats);

        logger.LogInformation(
            "За последний месяц найдено {Count} повторных записей",
            report.TotalRepeatAppointments);

        return report;
    }

    /// <summary>
    /// Возвращает клиентов нескольких мастеров в порядке возрастания даты рождения.
    /// </summary>
    public IReadOnlyList<ClientDto> GetClientsWithMultipleMasters()
    {
        var appointments = appointmentRepository.GetAll();
        var clients = clientRepository.GetAll();

        var multiMasterClientIds = appointments
            .GroupBy(a => a.ClientId)
            .Where(group =>
                group.Select(a => a.MasterId).Distinct().Count() > 1)
            .Select(group => group.Key)
            .ToHashSet();

        var result = clients
            .Where(c => multiMasterClientIds.Contains(c.Id))
            .OrderBy(c => c.BirthDate)
            .Select(c => c.ToDto())
            .ToList();

        logger.LogInformation(
            "Найдено {Count} клиентов нескольких мастеров",
            result.Count);

        return result;
    }
}