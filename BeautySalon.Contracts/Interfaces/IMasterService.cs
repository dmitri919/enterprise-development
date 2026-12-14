using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>Служба управления мастерами.</summary>
public interface IMasterService : ICrudService<MasterDto, CreateUpdateMasterDto>
{
    /// <summary>Записи к мастеру. null — мастер не найден (404).</summary>
    public Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(int masterId, CancellationToken cancellationToken = default);

    /// <summary>Клиенты мастера (distinct). null — мастер не найден.</summary>
    public Task<IReadOnlyList<ClientDto>?> GetClientsAsync(int masterId, CancellationToken cancellationToken = default);
}