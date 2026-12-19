using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Служба управления мастерами салона.
/// </summary>
public interface IMasterService
    : ICrudService<MasterDto, CreateUpdateMasterDto>
{
    /// <summary>
    /// Возвращает записи клиентов к указанному мастеру.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    /// <returns>
    /// Список записей или null, если мастер не найден.
    /// </returns>
    public Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(
        int masterId, CancellationToken ct);

    /// <summary>
    /// Возвращает клиентов указанного мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    /// <returns>
    /// Список клиентов или null, если мастер не найден.
    /// </returns>
    public Task<IReadOnlyList<ClientDto>?> GetClientsAsync(
        int masterId, CancellationToken ct);
}