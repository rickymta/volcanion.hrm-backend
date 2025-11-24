using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Attendance.Commands.CheckIn;

public record CheckInCommand(
    Guid EmployeeId,
    string AttendanceType,
    string Source,
    string? Notes
) : IRequest<Result<CheckInResponse>>;

public record CheckInResponse(
    Guid Id,
    Guid EmployeeId,
    DateTime CheckInAt
);
