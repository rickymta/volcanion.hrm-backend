using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Employees.Commands.CreateEmployee;

public record CreateEmployeeCommand(
    string EmployeeCode,
    Guid UserId,
    Guid? DepartmentId,
    string Position,
    DateTime DateOfJoining,
    string? Address,
    string? Phone,
    DateTime? DateOfBirth
) : IRequest<Result<EmployeeResponse>>;

public record EmployeeResponse(
    Guid Id,
    string EmployeeCode,
    Guid UserId,
    string UserName,
    Guid? DepartmentId,
    string? DepartmentName,
    string Position,
    DateTime DateOfJoining,
    string Status
);
