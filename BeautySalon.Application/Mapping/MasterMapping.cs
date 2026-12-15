using BeautySalon.Contracts.Dtos;
using BeautySalon.Domain.Models;

namespace BeautySalon.Application.Mapping;

/// <summary>Маппинг Master <-> DTO.</summary>
public static class MasterMapping
{
    public static MasterDto ToDto(this Master master) =>
        new(master.Id, master.FullName, master.Gender, master.BirthDate,
            master.PhoneNumber, master.PassportNumber,
            master.Specializations.ToList(), master.ExperienceYears);

    public static Master ToEntity(this CreateUpdateMasterDto dto) => new()
    {
        Id = 0,
        FullName = dto.FullName,
        Gender = dto.Gender,
        BirthDate = dto.BirthDate,
        PhoneNumber = dto.PhoneNumber,
        PassportNumber = dto.PassportNumber,
        Specializations = new HashSet<string>(dto.Specializations, StringComparer.OrdinalIgnoreCase),
        ExperienceYears = dto.ExperienceYears
    };

    public static void ApplyTo(this CreateUpdateMasterDto dto, Master master)
    {
        master.FullName = dto.FullName;
        master.Gender = dto.Gender;
        master.BirthDate = dto.BirthDate;
        master.PhoneNumber = dto.PhoneNumber;
        master.PassportNumber = dto.PassportNumber;
        master.Specializations.Clear();
        foreach (var spec in dto.Specializations) master.Specializations.Add(spec);
        master.ExperienceYears = dto.ExperienceYears;
    }
}