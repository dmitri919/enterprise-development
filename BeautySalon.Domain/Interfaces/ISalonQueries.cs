using BeautySalon.Domain.Analytics;
using BeautySalon.Domain.Models;

namespace BeautySalon.Domain.Interfaces;

/// <summary>
/// Выборки по связям и аналитические запросы салона.
/// </summary>
public interface ISalonQueries
{
    /// <summary>
    /// Возвращает записи клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Appointment>> ForClientAsync(
        int clientId, CancellationToken ct);

    /// <summary>
    /// Возвращает записи мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Appointment>> ForMasterAsync(
        int masterId, CancellationToken ct);

    /// <summary>
    /// Возвращает записи на услугу.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Appointment>> ForServiceAsync(
        int serviceId, CancellationToken ct);

    /// <summary>
    /// Находит мастеров клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Master>> MastersForClientAsync(
        int clientId, CancellationToken ct);

    /// <summary>
    /// Находит клиентов мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Client>> ClientsForMasterAsync(
        int masterId, CancellationToken ct);

    /// <summary>
    /// Находит мастеров с заданным минимальным стажем.
    /// </summary>
    /// <param name="years">Минимальный стаж в годах.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Master>> ExperiencedMastersAsync(
        int years, CancellationToken ct);

    /// <summary>
    /// Возвращает свободные интервалы между записями мастера за день.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="date">Дата посещения.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<FreeSlot>> FreeSlotsAsync(
        int masterId, DateOnly date, CancellationToken ct);

    /// <summary>
    /// Возвращает самые востребованные услуги.
    /// </summary>
    /// <param name="limit">Количество услуг.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<(int Id, string Name, int Count)>> PopularServicesAsync(
        int limit, CancellationToken ct);

    /// <summary>
    /// Возвращает клиентов с повторными записями в полуоткрытом интервале.
    /// </summary>
    /// <param name="start">Начало периода включительно.</param>
    /// <param name="until">Конец периода исключительно.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<RepeatClientStats>> RepeatClientsAsync(
        DateTime start, DateTime until, CancellationToken ct);

    /// <summary>
    /// Находит клиентов нескольких мастеров по возрастанию даты рождения.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<Client>> MultipleMastersAsync(
        CancellationToken ct);
}
