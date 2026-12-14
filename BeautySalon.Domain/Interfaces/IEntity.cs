namespace BeautySalon.Domain.Interfaces;

/// <summary>Сущность с целочисленным идентификатором.</summary>
public interface IEntity
{
    /// <summary>Уникальный идентификатор.</summary>
    public int Id { get; set; }
}