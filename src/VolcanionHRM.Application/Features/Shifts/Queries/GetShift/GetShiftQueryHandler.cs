using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Shifts.Commands.CreateShift;

namespace VolcanionHRM.Application.Features.Shifts.Queries.GetShift;

public class GetShiftQueryHandler : IRequestHandler<GetShiftQuery, Result<ShiftResponse>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly ICacheService _cacheService;

    public GetShiftQueryHandler(
        IShiftRepository shiftRepository,
        ICacheService cacheService)
    {
        _shiftRepository = shiftRepository;
        _cacheService = cacheService;
    }

    public async Task<Result<ShiftResponse>> Handle(GetShiftQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"shifts:{request.Id}";
        var cached = await _cacheService.GetAsync<ShiftResponse>(cacheKey, cancellationToken);
        if (cached != null)
        {
            return Result<ShiftResponse>.Success(cached);
        }

        var shift = await _shiftRepository.GetByIdAsync(request.Id, cancellationToken);
        if (shift == null)
        {
            return Result<ShiftResponse>.Failure("Shift not found");
        }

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

        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(30), cancellationToken);

        return Result<ShiftResponse>.Success(response);
    }
}
