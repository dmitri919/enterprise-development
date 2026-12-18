using BeautySalon.Enums;

namespace BeautySalon.Contracts.Dtos;

/// <summary>
/// Мастер салона красоты.
/// </summary>
/// <param name="Id">Идентификатор мастера.</param>
/// <param name="FullName">ФМО мастера.</param>
/// <param name="Gender">Пол мастера.</param>
/// <param name="BirthDate">Дата рождения мастера.</param>
/// <param name="PhoneNumber">Контактный телефон мастера.</param>
/// <param name="PassportNumber">Серия и номер паспорта мастера.</param>
/// <param name="Specializations">Список специализаций мастера.</param>
/// <param name="ExperienceYears">Стаж работы в годах.</param>
public sealed record MasterDto(
    int Id,
    string FullName,
    Gender Gender,
    DateOnly BirthDate,
    string PhoneNumber,
    string PassportNumber,
    IReadOnlyList<string> Specializations,
    int ExperienceYears);