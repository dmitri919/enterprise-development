namespace BeautySalon.Domain.Models;

/// <summary>
/// Мастер салона красоты.
/// </summary>
public class Master : Person
{
    /// <summary>
    /// Номер паспорта мастера.
    /// </summary>
    public required string PassportNumber { get; set; }

    /// <summary>
    /// Специализации мастера.
    /// </summary>
    public List<Specialization> Specializations { get; set; } = [];

    /// <summary>
    /// Стаж работы в годах.
    /// </summary>
    public required int ExperienceYears { get; set; }

    /// <summary>
    /// Строковое представление мастера.
    /// </summary>
    public override string ToString() =>
        $"Master: {base.ToString()}, " +
        $"Passport: {PassportNumber}, " +
        $"Specializations: {string.Join(", ", Specializations.Select(s => s.Name))}, " +
        $"Experience: {ExperienceYears} years";
}