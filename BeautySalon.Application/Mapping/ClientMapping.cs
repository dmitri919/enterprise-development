using BeautySalon.Contracts.Dtos;
using BeautySalon.Domain.Models;

namespace BeautySalon.Application.Mapping;

/// <summary>
/// Преобразует данные клиента между доменной моделью и DTO.
/// </summary>
public static class ClientMapping
{
    /// <summary>
    /// Создает DTO на основе данных клиента.
    /// </summary>
    /// <param name="client">Клиент салона.</param>
    public static ClientDto ToDto(this Client client) =>
        new(
            client.Id,
            client.FullName,
            client.Gender,
            client.BirthDate,
            client.PhoneNumber,
            client.LoyaltyPoints);

    /// <summary>
    /// Создает клиента на основе данных запроса.
    /// </summary>
    /// <param name="dto">Данные клиента.</param>
    public static Client ToEntity(this CreateUpdateClientDto dto) =>
        new()
        {
            Id = 0,
            FullName = dto.FullName,
            Gender = dto.Gender,
            BirthDate = dto.BirthDate,
            PhoneNumber = dto.PhoneNumber,
            LoyaltyPoints = dto.LoyaltyPoints
        };
}