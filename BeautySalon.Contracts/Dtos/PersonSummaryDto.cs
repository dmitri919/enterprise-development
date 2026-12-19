namespace BeautySalon.Contracts.Dtos;

/// <summary>
/// Краткие сведения о клиенте или мастере в записи.
/// </summary>
/// <param name="Id">Идентификатор человека.</param>
/// <param name="FullName">ФИО.</param>
public sealed record PersonSummaryDto(int Id, string FullName);
