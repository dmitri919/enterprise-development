using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Analytics;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>Аналитические запросы.</summary>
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

    /// <inheritdoc />
    public async Task<IReadOnlyList<MasterDto>> GetExperiencedMastersAsync(CancellationToken cancellationToken = default)
    {
        var masters = await masterRepository.GetAllAsync(cancellationToken);
        var result = masters
            .Where(m => m.ExperienceYears >= MinExperienceYears)
            .OrderByDescending(m => m.ExperienceYears)
            .Select(m => m.ToDto())
            .ToList();

        logger.LogInformation("Аналитика: мастера со стажем >= {Min} лет — {Count}", MinExperienceYears, result.Count);
        return result;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<FreeSlotDto>?> GetFreeSlotsAsync(int masterId, DateOnly date, CancellationToken cancellationToken = default)
    {
        if (await masterRepository.GetByIdAsync(masterId, cancellationToken) is null)
        {
            logger.LogWarning("Аналитика: мастер {MasterId} не найден", masterId);
            return null;
        }

        var servicesById = (await serviceRepository.GetAllAsync(cancellationToken)).ToDictionary(s => s.Id);
        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);

        var scheduled = appointments
            .Where(a => a.MasterId == masterId && DateOnly.FromDateTime(a.StartDateTime) == date)
            .Select(a => new { Start = a.StartDateTime, End = a.StartDateTime + servicesById[a.ServiceId].Duration })
            .OrderBy(x => x.Start)
            .ToList();

        var slots = scheduled
            .Zip(scheduled.Skip(1), (current, next) => new { Start = current.End, End = next.Start })
            .Where(gap => gap.End > gap.Start)
            .Select(gap => new FreeSlotDto(gap.Start, gap.End, (int)(gap.End - gap.Start).TotalMinutes))
            .ToList();

        logger.LogInformation("Аналитика: мастер {MasterId}, {Date} — {Count} окошек", masterId, date, slots.Count);
        return slots;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PopularServiceDto>> GetTopPopularServicesAsync(CancellationToken cancellationToken = default)
    {
        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        var services = await serviceRepository.GetAllAsync(cancellationToken);

        var top = appointments
            .GroupBy(a => a.ServiceId)
            .Join(services, g => g.Key, s => s.Id,
                (g, s) => new PopularServiceDto(s.Id, s.Name, g.Count()))
            .OrderByDescending(x => x.AppointmentCount)
            .ThenBy(x => x.ServiceId)
            .Take(TopServicesCount)
            .ToList();

        logger.LogInformation("Аналитика: топ-{Count} популярных услуг", TopServicesCount);
        return top;
    }

    /// <inheritdoc />
    public async Task<RepeatAppointmentsReportDto> GetRepeatAppointmentsReportAsync(CancellationToken cancellationToken = default)
    {
        var today = timeProvider.GetLocalNow().Date;
        var from = today.AddMonths(-1);
        var toExclusive = today.AddDays(1);

        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        var clientsById = (await clientRepository.GetAllAsync(cancellationToken)).ToDictionary(c => c.Id);

        var stats = appointments
            .Where(a => a.StartDateTime >= from && a.StartDateTime < toExclusive)
            .GroupBy(a => a.ClientId)
            .Where(g => g.Count() > 1)
            .Select(g => new ClientRepeatStatsDto(g.Key, clientsById[g.Key].FullName, g.Count(), g.Count() - 1))
            .OrderBy(x => x.ClientId)
            .ToList();

        var report = new RepeatAppointmentsReportDto(stats.Sum(x => x.RepeatAppointmentsCount), stats);
        logger.LogInformation("Аналитика: за месяц {Total} повторных записей у {Count} клиентов",
            report.TotalRepeatAppointments, stats.Count);
        return report;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ClientDto>> GetClientsWithMultipleMastersAsync(CancellationToken cancellationToken = default)
    {
        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        var clients = await clientRepository.GetAllAsync(cancellationToken);

        var multiMasterClientIds = appointments
            .GroupBy(a => a.ClientId)
            .Where(g => g.Select(a => a.MasterId).Distinct().Count() > 1)
            .Select(g => g.Key)
            .ToHashSet();

        var result = clients
            .Where(c => multiMasterClientIds.Contains(c.Id))
            .OrderBy(c => c.BirthDate)
            .Select(c => c.ToDto())
            .ToList();

        logger.LogInformation("Аналитика: клиенты нескольких мастеров — {Count}", result.Count);
        return result;
    }
}