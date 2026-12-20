using System.ComponentModel.DataAnnotations;
using BeautySalon.Contracts.Analytics;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>
/// Предоставляет результаты аналитических запросов салона.
/// </summary>
/// <param name="service">Служба аналитических запросов.</param>
/// <param name="timeProvider">Источник текущей даты и времени.</param>
/// <param name="logger">Журнал запросов контроллера.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public class AnalyticsController(
    IAnalyticsService service,
    TimeProvider timeProvider,
    ILogger<AnalyticsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает мастеров со стажем работы не менее пяти лет.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("experienced-masters")]
    [ProducesResponseType(
        typeof(IReadOnlyList<MasterDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MasterDto>>> GetExperiencedMasters(
        CancellationToken ct)
    {
        logger.LogInformation(
            "GET api/analytics/experienced-masters");

        return Ok(await service.GetExperiencedMastersAsync(ct));
    }

    /// <summary>
    /// Возвращает свободные интервалы между записями мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="date">
    /// Дата посещения. По умолчанию используется текущая дата.
    /// </param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("masters/{masterId}/free-slots")]
    [ProducesResponseType(
        typeof(IReadOnlyList<FreeSlotDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<FreeSlotDto>>> GetFreeSlots(
        [FromRoute, Range(1, int.MaxValue)] int masterId,
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        var day = date ??
            DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        logger.LogInformation(
            "Получение свободных интервалов мастера {MasterId} на {Date}",
            masterId, day);

        var result = await service.GetFreeSlotsAsync(masterId, day, ct);

        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Возвращает пять наиболее популярных услуг салона.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("top-services")]
    [ProducesResponseType(
        typeof(IReadOnlyList<PopularServiceDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PopularServiceDto>>> GetTopServices(
        CancellationToken ct)
    {
        logger.LogInformation("GET api/analytics/top-services");

        return Ok(await service.GetTopPopularServicesAsync(ct));
    }

    /// <summary>
    /// Возвращает отчёт о повторных записях за последний месяц.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("repeat-appointments")]
    [ProducesResponseType(
        typeof(RepeatAppointmentsReportDto),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<RepeatAppointmentsReportDto>> GetRepeatAppointments(
        CancellationToken ct)
    {
        logger.LogInformation(
            "GET api/analytics/repeat-appointments");

        return Ok(await service.GetRepeatAppointmentsReportAsync(ct));
    }

    /// <summary>
    /// Возвращает клиентов, записанных к нескольким мастерам.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("multi-master-clients")]
    [ProducesResponseType(
        typeof(IReadOnlyList<ClientDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetMultiMasterClients(
        CancellationToken ct)
    {
        logger.LogInformation(
            "GET api/analytics/multi-master-clients");

        return Ok(await service.GetClientsWithMultipleMastersAsync(ct));
    }
}
