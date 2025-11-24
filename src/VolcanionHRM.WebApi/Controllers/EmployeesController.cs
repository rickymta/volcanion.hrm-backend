using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VolcanionHRM.Application.Features.Employees.Commands.CreateEmployee;
using VolcanionHRM.Application.Features.Employees.Commands.DeleteEmployee;
using VolcanionHRM.Application.Features.Employees.Commands.UpdateEmployee;
using VolcanionHRM.Application.Features.Employees.Queries.GetEmployeeById;
using VolcanionHRM.Application.Features.Employees.Queries.GetEmployees;

namespace VolcanionHRM.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all employees with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetEmployees([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] Guid? departmentId = null)
    {
        var query = new GetEmployeesQuery(page, pageSize, search, departmentId);
        var result = await _mediator.Send(query);
        
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Data);
    }

    /// <summary>
    /// Get employee by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(Guid id)
    {
        var query = new GetEmployeeByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Data);
    }

    /// <summary>
    /// Create a new employee
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "HR,Admin")]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetEmployee), new { id = result.Data!.Id }, result.Data);
    }

    /// <summary>
    /// Update an existing employee
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<IActionResult> UpdateEmployee(Guid id, [FromBody] UpdateEmployeeRequest request)
    {
        var command = new UpdateEmployeeCommand(id, request.DepartmentId, request.Position, request.Address, request.Phone, request.DateOfBirth);
        var result = await _mediator.Send(command);
        
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    /// <summary>
    /// Delete an employee (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<IActionResult> DeleteEmployee(Guid id)
    {
        var command = new DeleteEmployeeCommand(id);
        var result = await _mediator.Send(command);
        
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }
}

public record UpdateEmployeeRequest(
    Guid? DepartmentId,
    string Position,
    string? Address,
    string? Phone,
    DateTime? DateOfBirth
);
