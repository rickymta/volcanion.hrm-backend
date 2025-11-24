using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VolcanionHRM.Application.Features.Contracts.Commands.CreateContract;
using VolcanionHRM.Application.Features.Contracts.Commands.TerminateContract;
using VolcanionHRM.Application.Features.Contracts.Queries.GetEmployeeContracts;

namespace VolcanionHRM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContractsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContractsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get active contracts for an employee
    /// </summary>
    [HttpGet("employee/{employeeId}")]
    [ProducesResponseType(typeof(List<ContractResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEmployeeContracts(Guid employeeId)
    {
        var query = new GetEmployeeContractsQuery(employeeId);
        var result = await _mediator.Send(query);

        return result.IsSuccess
            ? Ok(result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Create a new contract
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ContractResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateContractCommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetEmployeeContracts), new { employeeId = command.EmployeeId }, result.Data)
            : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Terminate a contract
    /// </summary>
    [HttpPost("{id}/terminate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Terminate(Guid id, [FromBody] TerminateContractCommand command)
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
