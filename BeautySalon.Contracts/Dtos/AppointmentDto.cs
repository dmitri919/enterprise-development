namespace BeautySalon.Contracts.Dtos;

/// <summary>Запись клиента на услугу к мастеру.</summary>
public sealed record AppointmentDto(
    int Id,
    int ClientId,
    int MasterId,
    int ServiceId,
    DateTime StartDateTime,
    bool IsRegularClient);