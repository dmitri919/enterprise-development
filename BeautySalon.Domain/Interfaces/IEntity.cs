namespace BeautySalon.Domain.Interfaces;

/// <summary>
/// Представляет сущность с идентификатором.
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Уникальный идентификатор сущности.
    /// </summary>
    public int Id { get; set; }
}