using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Shifts.Commands.CreateShift;

namespace VolcanionHRM.Application.Features.Shifts.Queries.GetAllShifts;

public class GetAllShiftsQueryHandler : IRequestHandler<GetAllShiftsQuery, Result<List<ShiftResponse>>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly ICacheService _cacheService;

    public GetAllShiftsQueryHandler(
        IShiftRepository shiftRepository,
        ICacheService cacheService)
    {
        _shiftRepository = shiftRepository;
        _cacheService = cacheService;
    }

    public async Task<Result<List<ShiftResponse>>> Handle(GetAllShiftsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"shifts:all:{request.ActiveOnly}:{request.Type}";
        var cached = await _cacheService.GetAsync<List<ShiftResponse>>(cacheKey, cancellationToken);
        if (cached != null)
        {
            return Result<List<ShiftResponse>>.Success(cached);
        }

        IEnumerable<Domain.Entities.Shift> shifts;

        if (request.Type.HasValue)
        {
            shifts = await _shiftRepository.GetByTypeAsync(request.Type.Value, cancellationToken);
        }
        else if (request.ActiveOnly)
        {
            shifts = await _shiftRepository.GetActiveShiftsAsync(cancellationToken);
        }
        else
        {
            shifts = await _shiftRepository.GetAllAsync(cancellationToken);
        }

        var response = shifts.Select(s => new ShiftResponse(
            s.Id,
            s.Name,
            s.Code,
            s.Type.ToString(),
            s.StartTime,
            s.EndTime,
            s.BreakDuration,
            s.WorkingHours,
            s.CheckInGracePeriodMinutes,
            s.CheckOutGracePeriodMinutes,
            s.IsActive,
            s.Description
        )).ToList();

        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(30), cancellationToken);

        return Result<List<ShiftResponse>>.Success(response);
    }
}
