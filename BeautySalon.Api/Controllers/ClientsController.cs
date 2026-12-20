using System.ComponentModel.DataAnnotations;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>
/// Управляет данными клиентов салона и их записями.
/// </summary>
/// <param name="service">Служба управления клиентами.</param>
/// <param name="logger">Журнал запросов контроллера.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public class ClientsController(
    IClientService service,
    ILogger<ClientsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает всех клиентов салона.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ClientDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("GET api/clients");

        return Ok(await service.GetAllAsync(ct));
    }

    /// <summary>
    /// Возвращает клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("{id}")]
    [ProducesResponseType(
        typeof(ClientDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClientDto>> GetById(
        [FromRoute, Range(1, int.MaxValue)] int id,
        CancellationToken ct)
    {
        logger.LogInformation("GET api/clients/{Id}", id);

        var dto = await service.GetByIdAsync(id, ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>
    /// Создаёт нового клиента.
    /// </summary>
    /// <param name="dto">Данные нового клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpPost]
    [ProducesResponseType(
        typeof(ClientDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<ActionResult<ClientDto>> Create(
        CreateUpdateClientDto dto,
        CancellationToken ct)
    {
        logger.LogInformation("POST api/clients");

        var created = await service.CreateAsync(dto, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    /// <summary>
    /// Обновляет данные клиента.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="dto">Измененные данные клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<IActionResult> Update(
        [FromRoute, Range(1, int.MaxValue)] int id,
        CreateUpdateClientDto dto,
        CancellationToken ct)
    {
        logger.LogInformation("PUT api/clients/{Id}", id);

        return await service.UpdateAsync(id, dto, ct)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Удаляет клиента из салона.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        [FromRoute, Range(1, int.MaxValue)] int id,
        CancellationToken ct)
    {
        logger.LogInformation("DELETE api/clients/{Id}", id);

        return await service.DeleteAsync(id, ct)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Возвращает записи клиента на услуги.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("{id}/appointments")]
    [ProducesResponseType(
        typeof(IReadOnlyList<AppointmentDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetAppointments(
        [FromRoute, Range(1, int.MaxValue)] int id,
        CancellationToken ct)
    {
        logger.LogInformation(
            "GET api/clients/{Id}/appointments", id);

        var result = await service.GetAppointmentsAsync(id, ct);

        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Возвращает мастеров, к которым записан клиент.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("{id}/masters")]
    [ProducesResponseType(
        typeof(IReadOnlyList<MasterDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<MasterDto>>> GetMasters(
        [FromRoute, Range(1, int.MaxValue)] int id,
        CancellationToken ct)
    {
        logger.LogInformation(
            "GET api/clients/{Id}/masters", id);

        var result = await service.GetMastersAsync(id, ct);

        return result is null ? NotFound() : Ok(result);
    }
}
