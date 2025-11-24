using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Shifts.Commands.CreateShift;

public record CreateShiftCommand(
    string Name,
    string Code,
    ShiftType Type,
    TimeSpan StartTime,
    TimeSpan EndTime,
    TimeSpan? BreakDuration,
    int CheckInGracePeriodMinutes,
    int CheckOutGracePeriodMinutes,
    string? Description
) : IRequest<Result<ShiftResponse>>;

public record ShiftResponse(
    Guid Id,
    string Name,
    string Code,
    string Type,
    TimeSpan StartTime,
    TimeSpan EndTime,
    TimeSpan? BreakDuration,
    decimal WorkingHours,
    int CheckInGracePeriodMinutes,
    int CheckOutGracePeriodMinutes,
    bool IsActive,
    string? Description
);
