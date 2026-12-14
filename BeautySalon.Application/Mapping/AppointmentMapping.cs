using BeautySalon.Contracts.Dtos;
using BeautySalon.Domain.Models;

namespace BeautySalon.Application.Mapping;

/// <summary>Маппинг Appointment <-> DTO.</summary>
public static class AppointmentMapping
{
    public static AppointmentDto ToDto(this Appointment appointment) =>
        new(appointment.Id, appointment.ClientId, appointment.MasterId,
            appointment.ServiceId, appointment.StartDateTime, appointment.IsRegularClient);

    public static Appointment ToEntity(this CreateUpdateAppointmentDto dto) => new()
    {
        Id = 0,
        ClientId = dto.ClientId,
        MasterId = dto.MasterId,
        ServiceId = dto.ServiceId,
        StartDateTime = dto.StartDateTime,
        IsRegularClient = dto.IsRegularClient
    };

    public static void ApplyTo(this CreateUpdateAppointmentDto dto, Appointment appointment)
    {
        appointment.ClientId = dto.ClientId;
        appointment.MasterId = dto.MasterId;
        appointment.ServiceId = dto.ServiceId;
        appointment.StartDateTime = dto.StartDateTime;
        appointment.IsRegularClient = dto.IsRegularClient;
    }
}