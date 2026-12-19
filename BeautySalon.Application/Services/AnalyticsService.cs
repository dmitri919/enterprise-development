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
/// <param name="queries">Аналитические запросы к базе.</param>
/// <param name="masters">Репозиторий мастеров.</param>
/// <param name="timeProvider">Источник текущей даты.</param>
/// <param name="logger">Журнал операций.</param>
public sealed class AnalyticsService(
    ISalonQueries queries,
    IAsyncRepository<Master> masters,
    TimeProvider timeProvider,
    ILogger<AnalyticsService> logger) : IAnalyticsService
{
    private const int MinExperienceYears = 5;
    private const int TopServicesCount = 5;

    /// <summary>
    /// Мастера со стажем не менее 5 лет.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<MasterDto>> GetExperiencedMastersAsync(CancellationToken ct)
    {
        var result = await queries.ExperiencedMastersAsync(MinExperienceYears, ct);
        logger.LogInformation("Найдено {Count} опытных мастеров", result.Count);
        return result.Select(m => m.ToDto()).ToList();
    }

    /// <summary>
    /// Окошки мастера за указанную дату.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="date">Дата посещения.</param>
    /// <returns>
    /// Список свободных интервалов или null,
    /// если мастер не найден.
    /// </returns>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<FreeSlotDto>?> GetFreeSlotsAsync(
        int masterId, DateOnly date, CancellationToken ct)
    {
        if (date.Year < 1000)
            throw new ValidationException("Недопустимая дата посещения");

        if (!await masters.AnyAsync(m => m.Id == masterId, ct))
            return null;

        var schedule = await queries.ScheduleAsync(masterId, date, ct);
        var slots = new List<FreeSlotDto>();
        for (var i = 1; i < schedule.Count; i++)
        {
            var previous = schedule[i - 1];
            var start = previous.Start + previous.Duration;
            var end = schedule[i].Start;
            if (start < end)
                slots.Add(new FreeSlotDto(start, end, (int)(end - start).TotalMinutes));
        }

        logger.LogInformation("У мастера {MasterId} на {Date} найдено {Count} окон",
            masterId, date, slots.Count);
        return slots;
    }

    /// <summary>
    /// Пять наиболее популярных услуг салона.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<PopularServiceDto>> GetTopPopularServicesAsync(CancellationToken ct)
    {
        var result = await queries.PopularServicesAsync(TopServicesCount, ct);
        logger.LogInformation("Получено {Count} популярных услуг", result.Count);
        return result.Select(s => new PopularServiceDto(s.Id, s.Name, s.Count)).ToList();
    }

    /// <summary>
    /// Повторные записи клиентов за последний месяц.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<RepeatAppointmentsReportDto> GetRepeatAppointmentsReportAsync(CancellationToken ct)
    {
        var today = timeProvider.GetLocalNow().Date;
        var rows = await queries.RepeatClientsAsync(today.AddMonths(-1), today.AddDays(1), ct);
        var clients = rows.Select(c => new ClientRepeatStatsDto(
            c.Id, c.Name, c.Count, c.Count - 1)).ToList();

        var total = clients.Sum(c => c.RepeatAppointmentsCount);
        logger.LogInformation("За последний месяц найдено {Count} повторных записей", total);
        return new RepeatAppointmentsReportDto(total, clients);
    }

    /// <summary>
    /// Клиенты, записанные к нескольким мастерам, по дате рождения.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<ClientDto>> GetClientsWithMultipleMastersAsync(CancellationToken ct)
    {
        var result = await queries.MultipleMastersAsync(ct);
        logger.LogInformation("Клиентов нескольких мастеров: {Count}", result.Count);
        return result.Select(c => c.ToDto()).ToList();
    }
}
