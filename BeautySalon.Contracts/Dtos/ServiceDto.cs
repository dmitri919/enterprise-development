using BeautySalon.Enums;

namespace BeautySalon.Contracts.Dtos;

/// <summary>Услуга салона.</summary>
public sealed record ServiceDto(
    int Id,
    string Name,
    ServiceCategory Category,
    decimal Price,
    int DurationMinutes);