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
    [HttpGet("experienced-masters")]
    [ProducesResponseType(
        typeof(IReadOnlyList<MasterDto>),
        StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<MasterDto>> GetExperiencedMasters()
    {
        logger.LogInformation(
            "GET api/analytics/experienced-masters");

        return Ok(service.GetExperiencedMasters());
    }

    /// <summary>
    /// Возвращает свободные интервалы между записями мастера.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="date">
    /// Дата посещения. По умолчанию используется текущая дата.
    /// </param>
    [HttpGet("masters/{masterId:int}/free-slots")]
    [ProducesResponseType(
        typeof(IReadOnlyList<FreeSlotDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<FreeSlotDto>> GetFreeSlots(
        int masterId,
        [FromQuery] DateOnly? date)
    {
        var day = date ??
            DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        logger.LogInformation(
            "Получение свободных интервалов мастера {MasterId} на {Date}",
            masterId, day);

        var result = service.GetFreeSlots(masterId, day);

        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Возвращает пять наиболее популярных услуг салона.
    /// </summary>
    [HttpGet("top-services")]
    [ProducesResponseType(
        typeof(IReadOnlyList<PopularServiceDto>),
        StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<PopularServiceDto>> GetTopServices()
    {
        logger.LogInformation("GET api/analytics/top-services");

        return Ok(service.GetTopPopularServices());
    }

    /// <summary>
    /// Возвращает отчёт о повторных записях за последний месяц.
    /// </summary>
    [HttpGet("repeat-appointments")]
    [ProducesResponseType(
        typeof(RepeatAppointmentsReportDto),
        StatusCodes.Status200OK)]
    public ActionResult<RepeatAppointmentsReportDto>
        GetRepeatAppointments()
    {
        logger.LogInformation(
            "GET api/analytics/repeat-appointments");

        return Ok(service.GetRepeatAppointmentsReport());
    }

    /// <summary>
    /// Возвращает клиентов, записанных к нескольким мастерам.
    /// </summary>
    [HttpGet("multi-master-clients")]
    [ProducesResponseType(
        typeof(IReadOnlyList<ClientDto>),
        StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ClientDto>>
        GetMultiMasterClients()
    {
        logger.LogInformation(
            "GET api/analytics/multi-master-clients");

        return Ok(service.GetClientsWithMultipleMasters());
    }
}