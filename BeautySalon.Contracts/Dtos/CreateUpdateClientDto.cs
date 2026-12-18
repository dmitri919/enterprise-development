using System.ComponentModel.DataAnnotations;
using BeautySalon.Enums;

namespace BeautySalon.Contracts.Dtos;

/// <summary>
/// Данные для создания или обновления клиента.
/// </summary>
public sealed record CreateUpdateClientDto
{
    /// <summary>
    /// ФИО.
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
    /// Дата рождения клиента.
    /// </summary>
    public required DateOnly BirthDate { get; init; }

    /// <summary>
    /// Номер телефона.
    /// </summary>
    [Required]
    [RegularExpression(@"^\+?\d{10,11}$", ErrorMessage = "Телефон: 10–11 цифр, допускается ведущий '+'")]
    public required string PhoneNumber { get; init; }

    /// <summary>
    /// Количество баллов в программе лояльности.
    /// </summary>
    [Range(0, int.MaxValue)]
    public int LoyaltyPoints { get; init; }
}