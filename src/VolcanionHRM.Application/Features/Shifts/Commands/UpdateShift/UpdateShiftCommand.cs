using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Shifts.Commands.UpdateShift;

public record UpdateShiftCommand(
    Guid Id,
    string Name,
    ShiftType Type,
    TimeSpan StartTime,
    TimeSpan EndTime,
    TimeSpan? BreakDuration,
    int CheckInGracePeriodMinutes,
    int CheckOutGracePeriodMinutes,
    string? Description
) : IRequest<Result<bool>>;
