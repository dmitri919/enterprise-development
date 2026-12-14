using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>CRUD записей на услуги.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AppointmentsController(IAppointmentService service, ILogger<AppointmentsController> logger) : ControllerBase
{
    /// <summary>Все записи.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("GET api/appointments");
        return Ok(await service.GetAllAsync(ct));
    }

    /// <summary>Запись по Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AppointmentDto>> GetById(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/appointments/{Id}", id);
        var dto = await service.GetByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>Создать запись (проверяется занятость мастера).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AppointmentDto>> Create(CreateUpdateAppointmentDto dto, CancellationToken ct)
    {
        logger.LogInformation("POST api/appointments: мастер {MasterId}, {Start}", dto.MasterId, dto.StartDateTime);
        var created = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновить запись.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, CreateUpdateAppointmentDto dto, CancellationToken ct)
    {
        logger.LogInformation("PUT api/appointments/{Id}", id);
        return await service.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
    }

    /// <summary>Удалить запись.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("DELETE api/appointments/{Id}", id);
        return await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }
}