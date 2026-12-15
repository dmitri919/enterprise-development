using System.ComponentModel.DataAnnotations;
using BeautySalon.Enums;

namespace BeautySalon.Contracts.Dtos;

/// <summary>Данные для создания/обновления услуги. Id назначает сервер.</summary>
public sealed record CreateUpdateServiceDto
{
    /// <summary>Название услуги.</summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(100, MinimumLength = 3)]
    public required string Name { get; init; }

    /// <summary>Категория.</summary>
    [EnumDataType(typeof(ServiceCategory))]
    public required ServiceCategory Category { get; init; }

    /// <summary>Стоимость в рублях.</summary>
    [Range(typeof(decimal), "1", "100000")]
    public required decimal Price { get; init; }

    /// <summary>Длительность в минутах (1–720).</summary>
    [Range(1, 720)]
    public required int DurationMinutes { get; init; }
}