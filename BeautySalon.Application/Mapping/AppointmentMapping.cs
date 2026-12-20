using BeautySalon.Contracts.Dtos;
using BeautySalon.Domain.Models;

namespace BeautySalon.Application.Mapping;

/// <summary>
/// Преобразует данные записи между доменной моделью и DTO.
/// </summary>
public static class AppointmentMapping
{
    /// <summary>
    /// Формирует ответ с данными о клиенте, мастере и услуге.
    /// </summary>
    /// <param name="details">Запись со связанными данными.</param>
    public static AppointmentDto ToDto(this AppointmentDetails details)
    {
        var appointment = details.Appointment;

        return new AppointmentDto(
            appointment.Id,
            new PersonSummaryDto(appointment.ClientId, details.ClientName),
            new PersonSummaryDto(appointment.MasterId, details.MasterName),
            details.Service.ToDto(),
            appointment.StartDateTime,
            appointment.IsRegularClient);
    }

    /// <summary>
    /// Создаёт запись клиента на основе данных запроса.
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