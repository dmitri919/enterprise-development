using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>CRUD справочника услуг и связанные записи.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ServicesController(IServiceService service, ILogger<ServicesController> logger) : ControllerBase
{
    /// <summary>Все услуги.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("GET api/services");
        return Ok(await service.GetAllAsync(ct));
    }

    /// <summary>Услуга по Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceDto>> GetById(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/services/{Id}", id);
        var dto = await service.GetByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>Создать услугу.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceDto>> Create(CreateUpdateServiceDto dto, CancellationToken ct)
    {
        logger.LogInformation("POST api/services");
        var created = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновить услугу.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, CreateUpdateServiceDto dto, CancellationToken ct)
    {
        logger.LogInformation("PUT api/services/{Id}", id);
        return await service.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
    }

    /// <summary>Удалить услугу.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("DELETE api/services/{Id}", id);
        return await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }

    /// <summary>Записи на услугу.</summary>
    [HttpGet("{id:int}/appointments")]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetAppointments(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/services/{Id}/appointments", id);
        var result = await service.GetAppointmentsAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }
}