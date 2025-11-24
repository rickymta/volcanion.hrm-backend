using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Employees.Commands.CreateEmployee;

namespace VolcanionHRM.Application.Features.Employees.Queries.GetEmployeeById;

public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeResponse>>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ICacheService _cacheService;

    public GetEmployeeByIdQueryHandler(
        IEmployeeRepository employeeRepository,
        ICacheService cacheService)
    {
        _employeeRepository = employeeRepository;
        _cacheService = cacheService;
    }

    public async Task<Result<EmployeeResponse>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"employee:{request.Id}";

        // Try cache first
        var cachedEmployee = await _cacheService.GetAsync<EmployeeResponse>(cacheKey, cancellationToken);
        if (cachedEmployee != null)
        {
            return Result<EmployeeResponse>.Success(cachedEmployee);
        }

        // Get from database
        var employee = await _employeeRepository.GetByIdAsync(request.Id, cancellationToken);
        if (employee == null)
        {
            return Result<EmployeeResponse>.Failure("Employee not found");
        }

        var response = new EmployeeResponse(
            employee.Id,
            employee.EmployeeCode,
            employee.UserId,
            employee.User.FullName,
            employee.DepartmentId,
            employee.Department?.Name,
            employee.Position,
            employee.DateOfJoining,
            employee.Status.ToString()
        );

        // Cache for 10 minutes
        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(10), cancellationToken);

        return Result<EmployeeResponse>.Success(response);
    }
}
