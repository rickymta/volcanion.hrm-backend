using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VolcanionHRM.Application.Features.Shifts.Commands.CreateShift;
using VolcanionHRM.Application.Features.Shifts.Commands.UpdateShift;
using VolcanionHRM.Application.Features.Shifts.Commands.DeleteShift;
using VolcanionHRM.Application.Features.Shifts.Queries.GetShift;
using VolcanionHRM.Application.Features.Shifts.Queries.GetAllShifts;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ShiftsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ShiftsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all shifts with optional filters
    /// </summary>
    /// <param name="activeOnly">Filter active shifts only</param>
    /// <param name="type">Filter by shift type</param>
    [HttpGet]
    [ProducesResponseType(typeof(List<ShiftResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = true, [FromQuery] ShiftType? type = null)
    {
        var query = new GetAllShiftsQuery(activeOnly, type);
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get shift by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetShiftQuery(id);
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Data)
            : NotFound(result.ErrorMessage);
    }

    /// <summary>
    /// Create a new shift
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateShiftCommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Update an existing shift
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateShiftCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest("ID mismatch");
        }

        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? NoContent()
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Soft delete a shift
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteShiftCommand(id);
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? NoContent()
            : NotFound(result.ErrorMessage);
    }
}
