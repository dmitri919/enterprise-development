using BeautySalon.Enums;

namespace BeautySalon.Contracts.Dtos;

/// <summary>Клиент салона красоты.</summary>
public sealed record ClientDto(
    int Id,
    string FullName,
    Gender Gender,
    DateOnly BirthDate,
    string PhoneNumber,
    int LoyaltyPoints);