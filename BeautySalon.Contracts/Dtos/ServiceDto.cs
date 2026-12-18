using BeautySalon.Enums;

namespace BeautySalon.Contracts.Dtos;

/// <summary>
/// Услуга салона красоты.
/// </summary>
/// <param name="Id">Идентификатор услуги.</param>
/// <param name="Name">Название услуги.</param>
/// <param name="Category">Категория услуги.</param>
/// <param name="Price">Стоимость услуги в рублях.</param>
/// <param name="DurationMinutes">Длительность услуги в минутах.</param>
public sealed record ServiceDto(
    int Id,
    string Name,
    ServiceCategory Category,
    decimal Price,
    int DurationMinutes);