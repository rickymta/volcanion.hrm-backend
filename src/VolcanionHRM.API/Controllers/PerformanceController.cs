using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VolcanionHRM.Application.Features.PerformanceReviews.Commands.CreatePerformanceReview;
using VolcanionHRM.Application.Features.PerformanceReviews.Commands.SubmitReview;
using VolcanionHRM.Application.Features.PerformanceReviews.Queries.GetEmployeeReviews;
using VolcanionHRM.Application.Features.KPIs.Commands.CreateKPI;
using VolcanionHRM.Application.Features.KPIs.Commands.UpdateKPIProgress;
using VolcanionHRM.Application.Features.KPIs.Queries.GetEmployeeKPIs;

namespace VolcanionHRM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PerformanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public PerformanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get employee performance reviews
    /// </summary>
    [HttpGet("reviews/employee/{employeeId}")]
    [ProducesResponseType(typeof(List<PerformanceReviewResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReviews(Guid employeeId)
    {
        var query = new GetEmployeeReviewsQuery(employeeId);
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Create a new performance review
    /// </summary>
    [HttpPost("reviews")]
    [ProducesResponseType(typeof(PerformanceReviewResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateReview([FromBody] CreatePerformanceReviewCommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetReviews), new { employeeId = command.EmployeeId }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Submit performance review with scores
    /// </summary>
    [HttpPost("reviews/{id}/submit")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitReview(Guid id, [FromBody] SubmitReviewCommand command)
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
    /// Get employee KPIs
    /// </summary>
    [HttpGet("kpis/employee/{employeeId}")]
    [ProducesResponseType(typeof(List<KPIResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetKPIs(Guid employeeId)
    {
        var query = new GetEmployeeKPIsQuery(employeeId);
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Create a new KPI
    /// </summary>
    [HttpPost("kpis")]
    [ProducesResponseType(typeof(KPIResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateKPI([FromBody] CreateKPICommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetKPIs), new { employeeId = command.EmployeeId }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Update KPI progress
    /// </summary>
    [HttpPatch("kpis/{id}/progress")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateProgress(Guid id, [FromBody] UpdateKPIProgressCommand command)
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
