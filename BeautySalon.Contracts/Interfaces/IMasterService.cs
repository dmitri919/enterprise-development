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
    /// <returns>
    /// Список записей или null, если мастер не найден.
    /// </returns>
    public IReadOnlyList<AppointmentDto>? GetAppointments(int masterId);

    /// <summary>
    /// Возвращает клиентов указанного мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <returns>
    /// Список клиентов или null, если мастер не найден.
    /// </returns>
    public IReadOnlyList<ClientDto>? GetClients(int masterId);
}