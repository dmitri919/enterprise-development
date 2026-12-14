using BeautySalon.Contracts.Dtos;
using BeautySalon.Domain.Models;

namespace BeautySalon.Application.Mapping;

/// <summary>Маппинг Client <-> DTO.</summary>
public static class ClientMapping
{
    public static ClientDto ToDto(this Client client) =>
        new(client.Id, client.FullName, client.Gender, client.BirthDate,
            client.PhoneNumber, client.LoyaltyPoints);

    public static Client ToEntity(this CreateUpdateClientDto dto) => new()
    {
        Id = 0,
        FullName = dto.FullName,
        Gender = dto.Gender,
        BirthDate = dto.BirthDate,
        PhoneNumber = dto.PhoneNumber,
        LoyaltyPoints = dto.LoyaltyPoints
    };

    public static void ApplyTo(this CreateUpdateClientDto dto, Client client)
    {
        client.FullName = dto.FullName;
        client.Gender = dto.Gender;
        client.BirthDate = dto.BirthDate;
        client.PhoneNumber = dto.PhoneNumber;
        client.LoyaltyPoints = dto.LoyaltyPoints;
    }
}