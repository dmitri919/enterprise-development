using BeautySalon.Contracts.Dtos;
using BeautySalon.Domain.Models;

namespace BeautySalon.Application.Mapping;

/// <summary>
/// Преобразует данные записи между доменной моделью и DTO.
/// </summary>
public static class AppointmentMapping
{
    /// <summary>
    /// Создает DTO на основе записи клиента.
    /// </summary>
    /// <param name="appointment">Запись клиента на услугу.</param>
    public static AppointmentDto ToDto(this Appointment appointment) =>
        new(
            appointment.Id,
            appointment.ClientId,
            appointment.MasterId,
            appointment.ServiceId,
            appointment.StartDateTime,
            appointment.IsRegularClient);

    /// <summary>
    /// Создает запись клиента на основе данных запроса.
    /// </summary>
    /// <param name="dto">Данные записи.</param>
    public static Appointment ToEntity(this CreateUpdateAppointmentDto dto) =>
        new()
        {
            Id = 0,
            ClientId = dto.ClientId,
            MasterId = dto.MasterId,
            ServiceId = dto.ServiceId,
            StartDateTime = dto.StartDateTime,
            IsRegularClient = dto.IsRegularClient
        };
}