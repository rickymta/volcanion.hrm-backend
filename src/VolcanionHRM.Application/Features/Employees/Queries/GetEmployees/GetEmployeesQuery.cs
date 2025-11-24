using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Employees.Commands.CreateEmployee;

namespace VolcanionHRM.Application.Features.Employees.Queries.GetEmployees;

public record GetEmployeesQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    Guid? DepartmentId = null
) : IRequest<Result<PagedResult<EmployeeResponse>>>;
