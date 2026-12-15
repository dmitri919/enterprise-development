using BeautySalon.Contracts.Dtos;
using BeautySalon.Domain.Models;

namespace BeautySalon.Application.Mapping;

/// <summary>Маппинг Service <-> DTO. "Длительность: TimeSpan (домен) <-> минуты (контракт)."</summary>
public static class ServiceMapping
{
    public static ServiceDto ToDto(this Service service) =>
        new(service.Id, service.Name, service.Category, service.Price,
            (int)service.Duration.TotalMinutes);

    public static Service ToEntity(this CreateUpdateServiceDto dto) => new()
    {
        Id = 0,
        Name = dto.Name,
        Category = dto.Category,
        Price = dto.Price,
        Duration = TimeSpan.FromMinutes(dto.DurationMinutes)
    };
}