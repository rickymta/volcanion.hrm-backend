using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.ShiftAssignments.Commands.AssignShift;

public class AssignShiftCommandHandler : IRequestHandler<AssignShiftCommand, Result<ShiftAssignmentResponse>>
{
    private readonly IShiftAssignmentRepository _assignmentRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public AssignShiftCommandHandler(
        IShiftAssignmentRepository assignmentRepository,
        IEmployeeRepository employeeRepository,
        IShiftRepository shiftRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _assignmentRepository = assignmentRepository;
        _employeeRepository = employeeRepository;
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result<ShiftAssignmentResponse>> Handle(AssignShiftCommand request, CancellationToken cancellationToken)
    {
        // Validate employee exists
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return Result<ShiftAssignmentResponse>.Failure("Employee not found");
        }

        // Validate shift exists
        var shift = await _shiftRepository.GetByIdAsync(request.ShiftId, cancellationToken);
        if (shift == null)
        {
            return Result<ShiftAssignmentResponse>.Failure("Shift not found");
        }

        if (!shift.IsActive)
        {
            return Result<ShiftAssignmentResponse>.Failure("Cannot assign inactive shift");
        }

        // Check for existing assignment on the same date
        var existingAssignment = await _assignmentRepository.GetByEmployeeAndDateAsync(
            request.EmployeeId, 
            request.Date, 
            cancellationToken);

        if (existingAssignment != null)
        {
            return Result<ShiftAssignmentResponse>.Failure($"Employee already has a shift assignment on {request.Date:yyyy-MM-dd}");
        }

        // Create assignment
        var assignment = new ShiftAssignment(
            request.EmployeeId,
            request.ShiftId,
            request.Date,
            request.AssignedBy,
            request.Type
        );

        // Set recurring pattern if applicable
        if (request.EndDate.HasValue && request.Pattern.HasValue)
        {
            assignment.SetRecurring(request.EndDate.Value, request.Pattern.Value);
        }

        await _assignmentRepository.AddAsync(assignment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        await _cacheService.RemoveByPrefixAsync($"shift_assignments:employee:{request.EmployeeId}", cancellationToken);

        var response = new ShiftAssignmentResponse(
            assignment.Id,
            assignment.EmployeeId,
            employee.User.FullName,
            assignment.ShiftId,
            shift.Name,
            shift.Code,
            assignment.Date,
            assignment.Type.ToString(),
            assignment.Status.ToString(),
            assignment.EndDate,
            assignment.Pattern?.ToString(),
            assignment.Notes
        );

        return Result<ShiftAssignmentResponse>.Success(response);
    }
}
