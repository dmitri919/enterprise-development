using BeautySalon.Enums;

namespace BeautySalon.Contracts.Dtos;

/// <summary>
/// Клиент салона красоты.
/// </summary>
/// <param name="Id">Идентификатор клиента.</param>
/// <param name="FullName">ФИО клиента.</param>
/// <param name="Gender">Пол клиента.</param>
/// <param name="BirthDate">Дата рождения клиента.</param>
/// <param name="PhoneNumber">Контактный телефон клиента.</param>
/// <param name="LoyaltyPoints">Количество баллов в программе лояльности.</param>
public sealed record ClientDto(
    int Id,
    string FullName,
    Gender Gender,
    DateOnly BirthDate,
    string PhoneNumber,
    int LoyaltyPoints);