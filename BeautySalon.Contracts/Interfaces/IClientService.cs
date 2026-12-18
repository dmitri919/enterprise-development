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
    /// <returns>
    /// Список записей или null, если клиент не найден.
    /// </returns>
    public IReadOnlyList<AppointmentDto>? GetAppointments(int clientId);

    /// <summary>
    /// Возвращает мастеров, к которым записан клиент.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <returns>
    /// Список мастеров без повторений или null,
    /// если клиент не найден.
    /// </returns>
    public IReadOnlyList<MasterDto>? GetMasters(int clientId);
}