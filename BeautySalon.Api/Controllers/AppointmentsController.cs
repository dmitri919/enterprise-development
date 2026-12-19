using System.ComponentModel.DataAnnotations;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>
/// Управляет записями клиентов на услуги салона красоты.
/// </summary>
/// <param name="service">Служба управления записями.</param>
/// <param name="logger">Журнал запросов контроллера.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public class AppointmentsController(
    IAppointmentService service,
    ILogger<AppointmentsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает все записи клиентов.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<AppointmentDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("GET api/appointments");

        return Ok(await service.GetAllAsync(ct));
    }

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("{id}")]
    [ProducesResponseType(
        typeof(AppointmentDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AppointmentDto>> GetById(
        [FromRoute, Range(1, int.MaxValue)] int id,
        CancellationToken ct)
    {
        logger.LogInformation("GET api/appointments/{Id}", id);

        var dto = await service.GetByIdAsync(id, ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>
    /// Создает запись клиента на услугу.
    /// </summary>
    /// <param name="dto">Данные новой записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpPost]
    [ProducesResponseType(
        typeof(AppointmentDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AppointmentDto>> Create(
        CreateUpdateAppointmentDto dto,
        CancellationToken ct)
    {
        logger.LogInformation(
            "POST api/appointments. Мастер {MasterId}, начало {Start}",
            dto.MasterId, dto.StartDateTime);

        var created = await service.CreateAsync(dto, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    /// <summary>
    /// Обновляет существующую запись клиента.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="dto">Измененные данные записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        [FromRoute, Range(1, int.MaxValue)] int id,
        CreateUpdateAppointmentDto dto,
        CancellationToken ct)
    {
        logger.LogInformation("PUT api/appointments/{Id}", id);

        return await service.UpdateAsync(id, dto, ct)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Удаляет запись клиента.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(
        [FromRoute, Range(1, int.MaxValue)] int id,
        CancellationToken ct)
    {
        logger.LogInformation("DELETE api/appointments/{Id}", id);

        return await service.DeleteAsync(id, ct)
            ? NoContent()
            : NotFound();
    }
}
