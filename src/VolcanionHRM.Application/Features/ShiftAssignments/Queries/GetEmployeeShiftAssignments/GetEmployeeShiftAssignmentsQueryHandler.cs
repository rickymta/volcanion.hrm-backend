using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.ShiftAssignments.Commands.AssignShift;

namespace VolcanionHRM.Application.Features.ShiftAssignments.Queries.GetEmployeeShiftAssignments;

public class GetEmployeeShiftAssignmentsQueryHandler : IRequestHandler<GetEmployeeShiftAssignmentsQuery, Result<List<ShiftAssignmentResponse>>>
{
    private readonly IShiftAssignmentRepository _assignmentRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ICacheService _cacheService;

    public GetEmployeeShiftAssignmentsQueryHandler(
        IShiftAssignmentRepository assignmentRepository,
        IEmployeeRepository employeeRepository,
        ICacheService cacheService)
    {
        _assignmentRepository = assignmentRepository;
        _employeeRepository = employeeRepository;
        _cacheService = cacheService;
    }

    public async Task<Result<List<ShiftAssignmentResponse>>> Handle(GetEmployeeShiftAssignmentsQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<List<ShiftAssignmentResponse>>.Failure("Employee not found");
        }

        IEnumerable<Domain.Entities.ShiftAssignment> assignments;

        if (request.FromDate.HasValue && request.ToDate.HasValue)
        {
            assignments = await _assignmentRepository.GetByDateRangeAsync(
                request.EmployeeId,
                request.FromDate.Value,
                request.ToDate.Value,
                cancellationToken);
        }
        else
        {
            assignments = await _assignmentRepository.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
        }

        var response = assignments.Select(a => new ShiftAssignmentResponse(
            a.Id,
            a.EmployeeId,
            a.Employee.User.FullName,
            a.ShiftId,
            a.Shift.Name,
            a.Shift.Code,
            a.Date,
            a.Type.ToString(),
            a.Status.ToString(),
            a.EndDate,
            a.Pattern?.ToString(),
            a.Notes
        )).ToList();

        return Result<List<ShiftAssignmentResponse>>.Success(response);
    }
}
