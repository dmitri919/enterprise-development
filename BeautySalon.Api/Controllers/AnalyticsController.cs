using BeautySalon.Contracts.Analytics;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>Аналитические запросы.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AnalyticsController(
    IAnalyticsService service,
    TimeProvider timeProvider,
    ILogger<AnalyticsController> logger) : ControllerBase
{
    /// <summary>1. Мастера со стажем не менее 5 лет.</summary>
    [HttpGet("experienced-masters")]
    [ProducesResponseType(typeof(IReadOnlyList<MasterDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MasterDto>>> GetExperiencedMasters(CancellationToken ct)
    {
        logger.LogInformation("GET api/analytics/experienced-masters");
        return Ok(await service.GetExperiencedMastersAsync(ct));
    }

    /// <summary>2. Окошки мастера за дату (сегодня).</summary>
    [HttpGet("masters/{masterId:int}/free-slots")]
    [ProducesResponseType(typeof(IReadOnlyList<FreeSlotDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<FreeSlotDto>>> GetFreeSlots(
        int masterId, [FromQuery] DateOnly? date, CancellationToken ct)
    {
        var day = date ?? DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        logger.LogInformation("GET api/analytics/masters/{MasterId}/free-slots на {Date}", masterId, day);

        var result = await service.GetFreeSlotsAsync(masterId, day, ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>3. Топ-5 популярных услуг.</summary>
    [HttpGet("top-services")]
    [ProducesResponseType(typeof(IReadOnlyList<PopularServiceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PopularServiceDto>>> GetTopServices(CancellationToken ct)
    {
        logger.LogInformation("GET api/analytics/top-services");
        return Ok(await service.GetTopPopularServicesAsync(ct));
    }

    /// <summary>4. Повторные записи клиентов за последний месяц.</summary>
    [HttpGet("repeat-appointments")]
    [ProducesResponseType(typeof(RepeatAppointmentsReportDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RepeatAppointmentsReportDto>> GetRepeatAppointments(CancellationToken ct)
    {
        logger.LogInformation("GET api/analytics/repeat-appointments");
        return Ok(await service.GetRepeatAppointmentsReportAsync(ct));
    }

    /// <summary>5. Клиенты нескольких мастеров, по дате рождения.</summary>
    [HttpGet("multi-master-clients")]
    [ProducesResponseType(typeof(IReadOnlyList<ClientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetMultiMasterClients(CancellationToken ct)
    {
        logger.LogInformation("GET api/analytics/multi-master-clients");
        return Ok(await service.GetClientsWithMultipleMastersAsync(ct));
    }
}