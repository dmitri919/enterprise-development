using BeautySalon.Contracts.Dtos;
using BeautySalon.Domain.Models;

namespace BeautySalon.Application.Mapping;

/// <summary>
/// Преобразует данные услуги между доменной моделью и DTO.
/// </summary>
public static class ServiceMapping
{
    /// <summary>
    /// Создаёт DTO услуги с длительностью в минутах.
    /// </summary>
    /// <param name="service">Услуга салона.</param>
    public static ServiceDto ToDto(this Service service) =>
        new(
            service.Id,
            service.Name,
            service.Category,
            service.Price,
            (int)service.Duration.TotalMinutes);

    /// <summary>
    /// Создаёт услугу и преобразует длительность из минут в TimeSpan.
    /// </summary>
    /// <param name="dto">Данные услуги.</param>
    public static Service ToEntity(this CreateUpdateServiceDto dto) =>
        new()
        {
            Id = 0,
            Name = dto.Name,
            Category = dto.Category,
            Price = dto.Price,
            Duration = TimeSpan.FromMinutes(dto.DurationMinutes)
        };
}