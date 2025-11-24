using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VolcanionHRM.Application.Features.OvertimeRecords.Commands.CreateOvertimeRecord;
using VolcanionHRM.Application.Features.OvertimeRecords.Commands.ApproveOvertimeRecord;
using VolcanionHRM.Application.Features.OvertimeRecords.Commands.RejectOvertimeRecord;
using VolcanionHRM.Application.Features.OvertimeRecords.Queries.GetPendingOvertimeRecords;

namespace VolcanionHRM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OvertimeController : ControllerBase
{
    private readonly IMediator _mediator;

    public OvertimeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all pending overtime records for approval
    /// </summary>
    [HttpGet("pending")]
    [ProducesResponseType(typeof(List<OvertimeRecordResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPendingRecords()
    {
        var query = new GetPendingOvertimeRecordsQuery();
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Create a new overtime record
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(OvertimeRecordResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateOvertimeRecordCommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetPendingRecords), result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Approve overtime record
    /// </summary>
    [HttpPost("{id}/approve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApproveOvertimeRecordCommand command)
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
    /// Reject overtime record
    /// </summary>
    [HttpPost("{id}/reject")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectOvertimeRecordCommand command)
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
}
