using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Employees.Commands.UpdateEmployee;

public record UpdateEmployeeCommand(
    Guid Id,
    Guid? DepartmentId,
    string Position,
    string? Address,
    string? Phone,
    DateTime? DateOfBirth
) : IRequest<Result<Guid>>;
