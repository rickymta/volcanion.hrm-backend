using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.Shifts.Commands.CreateShift;

public class CreateShiftCommandHandler : IRequestHandler<CreateShiftCommand, Result<ShiftResponse>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public CreateShiftCommandHandler(
        IShiftRepository shiftRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService)
    {
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<Result<ShiftResponse>> Handle(CreateShiftCommand request, CancellationToken cancellationToken)
    {
        // Check if code already exists
        if (await _shiftRepository.CodeExistsAsync(request.Code, cancellationToken))
        {
            return Result<ShiftResponse>.Failure("Shift code already exists");
        }

        // Create shift
        var shift = new Shift(
            request.Name,
            request.Code,
            request.StartTime,
            request.EndTime,
            request.Type
        );

        if (request.BreakDuration.HasValue)
        {
            shift.SetBreak(request.BreakDuration.Value);
        }

        await _shiftRepository.AddAsync(shift, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        await _cacheService.RemoveByPrefixAsync("shifts:", cancellationToken);

        var response = new ShiftResponse(
            shift.Id,
            shift.Name,
            shift.Code,
            shift.Type.ToString(),
            shift.StartTime,
            shift.EndTime,
            shift.BreakDuration,
            shift.WorkingHours,
            shift.CheckInGracePeriodMinutes,
            shift.CheckOutGracePeriodMinutes,
            shift.IsActive,
            shift.Description
        );

        return Result<ShiftResponse>.Success(response);
    }
}
