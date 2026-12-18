using System.ComponentModel.DataAnnotations;
using BeautySalon.Enums;

namespace BeautySalon.Contracts.Dtos;

/// <summary>
/// Данные для создания или обновления мастера.
/// </summary>
public sealed record CreateUpdateMasterDto
{
    /// <summary>
    /// Фамилия, имя и отчество.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(150, MinimumLength = 5)]
    public required string FullName { get; init; }

    /// <summary>
    /// Пол.
    /// </summary>
    [EnumDataType(typeof(Gender))]
    public required Gender Gender { get; init; }

    /// <summary>
    /// Дата рождения.
    /// </summary>
    public required DateOnly BirthDate { get; init; }

    /// <summary>
    /// Номер телефона.
    /// </summary>
    [Required]
    [RegularExpression(@"^\+?\d{10,11}$")]
    public required string PhoneNumber { get; init; }

    /// <summary>
    /// Серия и номер паспорта.
    /// </summary>
    [Required]
    [StringLength(20, MinimumLength = 6)]
    public required string PassportNumber { get; init; }

    /// <summary>
    /// Список специализаций мастера.
    /// </summary>
    [Required]
    [MinLength(1, ErrorMessage = "Укажите хотя бы одну специализацию")]
    public required IReadOnlyList<string> Specializations { get; init; }

    /// <summary>
    /// Стаж работы в годах.
    /// </summary>
    [Range(0, 60)]
    public required int ExperienceYears { get; init; }
}