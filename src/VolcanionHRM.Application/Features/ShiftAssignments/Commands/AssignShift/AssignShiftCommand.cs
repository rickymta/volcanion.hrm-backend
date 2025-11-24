using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.ShiftAssignments.Commands.AssignShift;

public record AssignShiftCommand(
    Guid EmployeeId,
    Guid ShiftId,
    DateTime Date,
    Guid AssignedBy,
    AssignmentType Type = AssignmentType.Regular,
    DateTime? EndDate = null,
    RecurrencePattern? Pattern = null,
    string? Notes = null
) : IRequest<Result<ShiftAssignmentResponse>>;

public record ShiftAssignmentResponse(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    Guid ShiftId,
    string ShiftName,
    string ShiftCode,
    DateTime Date,
    string Type,
    string Status,
    DateTime? EndDate,
    string? Pattern,
    string? Notes
);
