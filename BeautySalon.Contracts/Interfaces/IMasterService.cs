using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Служба управления мастерами
/// </summary>
public interface IMasterService : ICrudService<MasterDto, CreateUpdateMasterDto>
{
    /// <summary>
    /// Записи к мастеру.
    /// </summary>
    public Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(int masterId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Клиенты мастера (distinct).
    /// </summary>
    public IReadOnlyList<ClientDto>? GetClientsAsync(int masterId);
}