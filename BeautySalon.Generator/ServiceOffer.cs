namespace BeautySalon.Generator;

/// <summary>
/// Услуга мастера.
/// </summary>
/// <param name="MasterId">Идентификатор мастера.</param>
/// <param name="ServiceId">Идентификатор услуги.</param>
public sealed record ServiceOffer(int MasterId, int ServiceId);
