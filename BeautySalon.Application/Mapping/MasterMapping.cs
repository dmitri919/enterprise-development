using BeautySalon.Contracts.Dtos;
using BeautySalon.Domain.Models;

namespace BeautySalon.Application.Mapping;

/// <summary>
/// Преобразует данные мастера между доменной моделью и DTO.
/// </summary>
public static class MasterMapping
{
    /// <summary>
    /// Создаёт DTO на основе данных мастера.
    /// </summary>
    /// <param name="master">Мастер салона.</param>
    public static MasterDto ToDto(this Master master) =>
        new(
            master.Id,
            master.FullName,
            master.Gender,
            master.BirthDate,
            master.PhoneNumber,
            master.PassportNumber,
            master.Specializations
                .Select(s => s.Name)
                .ToList(),
            master.ExperienceYears);

    /// <summary>
    /// Создаёт мастера на основе данных запроса.
    /// Повторяющиеся специализации исключаются
    /// без учёта регистра.
    /// </summary>
    /// <param name="dto">Данные мастера.</param>
    public static Master ToEntity(this CreateUpdateMasterDto dto) =>
        new()
        {
            Id = 0,
            FullName = dto.FullName,
            Gender = dto.Gender,
            BirthDate = dto.BirthDate,
            PhoneNumber = dto.PhoneNumber,
            PassportNumber = dto.PassportNumber,
            Specializations = dto.Specializations
                .Select(name => name.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(name => new Specialization
                {
                    Name = name
                })
                .ToList(),
            ExperienceYears = dto.ExperienceYears
        };
}