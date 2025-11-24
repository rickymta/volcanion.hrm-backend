using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Employees.Commands.CreateEmployee;

namespace VolcanionHRM.Application.Features.Employees.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery(Guid Id) : IRequest<Result<EmployeeResponse>>;
