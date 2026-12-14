namespace BeautySalon.Contracts.Analytics;

/// <summary>Популярность услуги: количество записей на неё.</summary>
public sealed record PopularServiceDto(
    int ServiceId,
    string Name,
    int AppointmentCount);