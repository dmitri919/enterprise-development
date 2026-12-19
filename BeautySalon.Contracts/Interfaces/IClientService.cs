using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Служба управления клиентами салона.
/// </summary>
public interface IClientService
    : ICrudService<ClientDto, CreateUpdateClientDto>
{
    /// <summary>
    /// Возвращает записи указанного клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    /// <returns>
    /// Список записей или null, если клиент не найден.
    /// </returns>
    public Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(
        int clientId, CancellationToken ct);

    /// <summary>
    /// Возвращает мастеров, к которым записан клиент.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    /// <returns>
    /// Список мастеров без повторений или null,
    /// если клиент не найден.
    /// </returns>
    public Task<IReadOnlyList<MasterDto>?> GetMastersAsync(
        int clientId, CancellationToken ct);
}