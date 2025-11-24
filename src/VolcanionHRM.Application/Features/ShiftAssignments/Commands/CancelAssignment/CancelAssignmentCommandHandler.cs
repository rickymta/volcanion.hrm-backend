using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.ShiftAssignments.Commands.CancelAssignment;

public class CancelAssignmentCommandHandler : IRequestHandler<CancelAssignmentCommand, Result<bool>>
{
    private readonly IShiftAssignmentRepository _assignmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public CancelAssignmentCommandHandler(
        IShiftAssignmentRepository assignmentRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _assignmentRepository = assignmentRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result<bool>> Handle(CancelAssignmentCommand request, CancellationToken cancellationToken)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(request.Id, cancellationToken);
        if (assignment == null)
        {
            return Result<bool>.Failure("Shift assignment not found");
        }

        assignment.Cancel(request.Reason);
        _assignmentRepository.Update(assignment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        await _cacheService.RemoveByPrefixAsync($"shift_assignments:employee:{assignment.EmployeeId}", cancellationToken);

        return Result<bool>.Success(true);
    }
}
