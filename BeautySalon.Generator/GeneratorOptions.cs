namespace BeautySalon.Generator;

/// <summary>
/// Клиенты и доступные услуги из начального набора данных салона.
/// </summary>
public sealed class GeneratorOptions
{
    /// <summary>
    /// Идентификаторы клиентов, для которых создаются записи.
    /// </summary>
    public int[] ClientIds { get; init; } = [];

    /// <summary>
    /// Услуги, которые могут выполнять конкретные мастера.
    /// </summary>
    public ServiceOffer[] Offers { get; init; } = [];
}
