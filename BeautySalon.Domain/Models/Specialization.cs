using BeautySalon.Domain.Interfaces;

namespace BeautySalon.Domain.Models;

/// <summary>
/// Специализация, которой могут владеть несколько мастеров.
/// </summary>
public sealed class Specialization : IEntity
{
    /// <summary>
    /// Идентификатор специализации.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название специализации.
    /// </summary>
    public required string Name { get; init; }
}