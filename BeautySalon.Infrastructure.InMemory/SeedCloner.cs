using BeautySalon.Domain.Models;

namespace BeautySalon.Infrastructure.InMemory;

/// <summary>Создание независимых копий сущностей.</summary>
internal static class SeedCloner
{
    public static Client Clone(this Client c) => new()
    {
        Id = c.Id,
        FullName = c.FullName,
        Gender = c.Gender,
        BirthDate = c.BirthDate,
        PhoneNumber = c.PhoneNumber,
        LoyaltyPoints = c.LoyaltyPoints
    };

    public static Master Clone(this Master m) => new()
    {
        Id = m.Id,
        FullName = m.FullName,
        Gender = m.Gender,
        BirthDate = m.BirthDate,
        PhoneNumber = m.PhoneNumber,
        PassportNumber = m.PassportNumber,
        Specializations = new HashSet<string>(m.Specializations, StringComparer.OrdinalIgnoreCase),
        ExperienceYears = m.ExperienceYears
    };

    public static Service Clone(this Service s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Category = s.Category,
        Price = s.Price,
        Duration = s.Duration
    };

    public static Appointment Clone(this Appointment a) => new()
    {
        Id = a.Id,
        ClientId = a.ClientId,
        MasterId = a.MasterId,
        ServiceId = a.ServiceId,
        StartDateTime = a.StartDateTime,
        IsRegularClient = a.IsRegularClient
    };
}