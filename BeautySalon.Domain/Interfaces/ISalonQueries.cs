using BeautySalon.Domain.Analytics;
using BeautySalon.Domain.Models;

namespace BeautySalon.Domain.Interfaces;

/// <summary>
/// Выборки по связям и аналитические запросы салона.
/// </summary>
public interface ISalonQueries
{
    /// <summary>
    /// Проверяет, есть ли записи у клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> HasClientAppointmentsAsync(int clientId, CancellationToken ct);

    /// <summary>
    /// Проверяет, есть ли записи к мастеру.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> HasMasterAppointmentsAsync(int masterId, CancellationToken ct);

    /// <summary>
    /// Проверяет, есть ли записи на услугу.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> HasServiceAppointmentsAsync(int serviceId, CancellationToken ct);

    /// <summary>
    /// Проверяет, принадлежит ли номер паспорта другому мастеру.
    /// </summary>
    /// <param name="passportNumber">Серия и номер паспорта.</param>
    /// <param name="exceptMasterId">Текущий мастер при изменении или null при создании.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> IsPassportTakenAsync(
        string passportNumber, int? exceptMasterId, CancellationToken ct);

    /// <summary>
    /// Возвращает записи салона по возрастанию идентификатора.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<AppointmentDetails>> GetAppointmentsAsync(CancellationToken ct);

    /// <summary>
    /// Находит запись с данными клиента, мастера и услуги.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<AppointmentDetails?> GetAppointmentAsync(int id, CancellationToken ct);

    /// <summary>
    /// Возвращает записи клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<AppointmentDetails>> ForClientAsync(
        int clientId, CancellationToken ct);

    /// <summary>
    /// Возвращает записи мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<AppointmentDetails>> ForMasterAsync(
        int masterId, CancellationToken ct);

    /// <summary>
    /// Возвращает записи на услугу.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<List<AppointmentDetails>> ForServiceAsync(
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
