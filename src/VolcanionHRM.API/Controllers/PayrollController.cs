using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VolcanionHRM.Application.Features.PayrollComponents.Commands.CreatePayrollComponent;
using VolcanionHRM.Application.Features.PayrollComponents.Queries.GetActivePayrollComponents;

namespace VolcanionHRM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PayrollController : ControllerBase
{
    private readonly IMediator _mediator;

    public PayrollController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all active payroll components
    /// </summary>
    [HttpGet("components")]
    [ProducesResponseType(typeof(List<PayrollComponentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetComponents()
    {
        var query = new GetActivePayrollComponentsQuery();
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Create a new payroll component
    /// </summary>
    [HttpPost("components")]
    [ProducesResponseType(typeof(PayrollComponentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateComponent([FromBody] CreatePayrollComponentCommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetComponents), result.Data)
            : BadRequest(result.ErrorMessage);
    }
}
