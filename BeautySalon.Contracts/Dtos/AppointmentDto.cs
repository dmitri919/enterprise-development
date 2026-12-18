namespace BeautySalon.Contracts.Dtos;

/// <summary>
/// Запись клиента на услугу к мастеру.
/// </summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="MasterId">Идентификатор мастера.</param>
/// <param name="ServiceId">Идентификатор услуги.</param>
/// <param name="StartDateTime">Дата и время начала сеанса.</param>
/// <param name="IsRegularClient">Постоянный ли клиент.</param>
public sealed record AppointmentDto(
    int Id,
    int ClientId,
    int MasterId,
    int ServiceId,
    DateTime StartDateTime,
    bool IsRegularClient);