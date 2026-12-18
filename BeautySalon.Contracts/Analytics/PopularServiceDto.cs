namespace BeautySalon.Contracts.Analytics;

/// <summary>
/// Количество записей на услугу салона.
/// </summary>
/// <param name="ServiceId">Идентификатор услуги.</param>
/// <param name="Name">Название услуги.</param>
/// <param name="AppointmentCount">Количество записей на услугу.</param>
public sealed record PopularServiceDto(
    int ServiceId,
    string Name,
    int AppointmentCount);