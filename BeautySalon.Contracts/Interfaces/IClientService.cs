using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Служба управления клиентами.
/// </summary>
public interface IClientService : ICrudService<ClientDto, CreateUpdateClientDto>
{
    /// <summary>Записи клиента. null — клиент не найден (404), пустой список — записей нет (200).</summary>
    public IReadOnlyList<AppointmentDto>? GetAppointments(int clientId);

    /// <summary>Мастера, к которым записан клиент (distinct). null — клиент не найден.</summary>
    public IReadOnlyList<MasterDto>? GetMasters(int clientId);
}