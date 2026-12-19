namespace BeautySalon.Contracts.Dtos;

/// <summary>
/// Запись клиента на услугу к мастеру.
/// </summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="Client">Краткие сведения о клиенте.</param>
/// <param name="Master">Краткие сведения о мастере.</param>
/// <param name="Service">Услуга из каталога.</param>
/// <param name="StartDateTime">Дата и время начала сеанса.</param>
/// <param name="IsRegularClient">Постоянный ли клиент.</param>
public sealed record AppointmentDto(
    int Id,
    PersonSummaryDto Client,
    PersonSummaryDto Master,
    ServiceDto Service,
    DateTime StartDateTime,
    bool IsRegularClient)
{
    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    public int ClientId => Client.Id;

    /// <summary>
    /// Идентификатор мастера.
    /// </summary>
    public int MasterId => Master.Id;

    /// <summary>
    /// Идентификатор услуги.
    /// </summary>
    public int ServiceId => Service.Id;
}
