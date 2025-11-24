using MediatR;
using System.Text.Json;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Employees.Commands.CreateEmployee;

namespace VolcanionHRM.Application.Features.Employees.Queries.GetEmployees;

public class GetEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, Result<PagedResult<EmployeeResponse>>>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ICacheService _cacheService;

    public GetEmployeesQueryHandler(
        IEmployeeRepository employeeRepository,
        ICacheService cacheService)
    {
        _employeeRepository = employeeRepository;
        _cacheService = cacheService;
    }

    public async Task<Result<PagedResult<EmployeeResponse>>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        // Generate cache key
        var cacheKey = $"employees:page:{request.Page}:size:{request.PageSize}:search:{request.Search}:dept:{request.DepartmentId}";

        // Try to get from cache
        var cachedResult = await _cacheService.GetAsync<PagedResult<EmployeeResponse>>(cacheKey, cancellationToken);
        if (cachedResult != null)
        {
            return Result<PagedResult<EmployeeResponse>>.Success(cachedResult);
        }

        // Get from database
        var (employees, totalCount) = await _employeeRepository.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.Search,
            request.DepartmentId,
            cancellationToken
        );

        var employeeResponses = employees.Select(e => new EmployeeResponse(
            e.Id,
            e.EmployeeCode,
            e.UserId,
            e.User.FullName,
            e.DepartmentId,
            e.Department?.Name,
            e.Position,
            e.DateOfJoining,
            e.Status.ToString()
        )).ToList();

        var pagedResult = new PagedResult<EmployeeResponse>(
            employeeResponses,
            request.Page,
            request.PageSize,
            totalCount
        );

        // Cache for 5 minutes
        await _cacheService.SetAsync(cacheKey, pagedResult, TimeSpan.FromMinutes(5), cancellationToken);

        return Result<PagedResult<EmployeeResponse>>.Success(pagedResult);
    }
}
