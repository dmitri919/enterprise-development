using BeautySalon.Contracts.Analytics;
using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Предоставляет аналитические данные о работе салона.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Возвращает мастеров со стажем не менее пяти лет.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<IReadOnlyList<MasterDto>> GetExperiencedMastersAsync(
        CancellationToken ct);

    /// <summary>
    /// Возвращает свободные интервалы мастера за указанную дату.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="date">Дата посещения.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    /// <returns>
    /// Список свободных интервалов или null,
    /// если мастер не найден.
    /// </returns>
    public Task<IReadOnlyList<FreeSlotDto>?> GetFreeSlotsAsync(
        int masterId, DateOnly date, CancellationToken ct);

    /// <summary>
    /// Возвращает пять наиболее популярных услуг салона.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<IReadOnlyList<PopularServiceDto>> GetTopPopularServicesAsync(
        CancellationToken ct);

    /// <summary>
    /// Возвращает отчёт о повторных записях за последний месяц.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<RepeatAppointmentsReportDto> GetRepeatAppointmentsReportAsync(
        CancellationToken ct);

    /// <summary>
    /// Возвращает клиентов нескольких мастеров по дате рождения.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<IReadOnlyList<ClientDto>> GetClientsWithMultipleMastersAsync(
        CancellationToken ct);
}