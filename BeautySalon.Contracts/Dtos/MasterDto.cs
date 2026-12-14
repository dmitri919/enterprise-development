using BeautySalon.Enums;

namespace BeautySalon.Contracts.Dtos;

/// <summary>Мастер салона красоты.</summary>
public sealed record MasterDto(
    int Id,
    string FullName,
    Gender Gender,
    DateOnly BirthDate,
    string PhoneNumber,
    string PassportNumber,
    IReadOnlyList<string> Specializations,
    int ExperienceYears);