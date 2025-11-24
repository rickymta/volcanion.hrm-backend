using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VolcanionHRM.Application.Features.Recruitment.Commands.CreateCandidate;
using VolcanionHRM.Application.Features.Recruitment.Commands.UpdateCandidateStatus;
using VolcanionHRM.Application.Features.Recruitment.Commands.ScheduleInterview;
using VolcanionHRM.Application.Features.Recruitment.Commands.CompleteInterview;
using VolcanionHRM.Application.Features.Recruitment.Queries.GetCandidatesByStatus;
using VolcanionHRM.Application.Features.Recruitment.Queries.GetCandidateInterviews;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecruitmentController : ControllerBase
{
    private readonly IMediator _mediator;

    public RecruitmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get candidates by status with pagination
    /// </summary>
    [HttpGet("candidates")]
    [ProducesResponseType(typeof(PagedResult<CandidateResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCandidates(
        [FromQuery] CandidateStatus? status = null,
        [FromQuery] Guid? jobPositionId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = new GetCandidatesByStatusQuery(status, jobPositionId, page, pageSize);
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Create a new candidate
    /// </summary>
    [HttpPost("candidates")]
    [ProducesResponseType(typeof(CandidateResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCandidate([FromBody] CreateCandidateCommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetCandidates), result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Update candidate status
    /// </summary>
    [HttpPatch("candidates/{id}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateCandidateStatusCommand command)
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
    /// Get candidate interviews
    /// </summary>
    [HttpGet("candidates/{candidateId}/interviews")]
    [ProducesResponseType(typeof(List<InterviewResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInterviews(Guid candidateId)
    {
        var query = new GetCandidateInterviewsQuery(candidateId);
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Schedule an interview
    /// </summary>
    [HttpPost("interviews")]
    [ProducesResponseType(typeof(InterviewResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ScheduleInterview([FromBody] ScheduleInterviewCommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetInterviews), new { candidateId = command.CandidateId }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Complete interview with scores
    /// </summary>
    [HttpPost("interviews/{id}/complete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CompleteInterview(Guid id, [FromBody] CompleteInterviewCommand command)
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
