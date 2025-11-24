using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.OvertimeRecords.Commands.CreateOvertimeRecord;

public record CreateOvertimeRecordCommand(
    Guid EmployeeId,
    DateTime Date,
    TimeSpan StartTime,
    TimeSpan EndTime,
    OvertimeType Type,
    string Reason
) : IRequest<Result<OvertimeRecordResponse>>;

public record OvertimeRecordResponse(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    DateTime Date,
    TimeSpan StartTime,
    TimeSpan EndTime,
    string Type,
    decimal Hours,
    decimal Multiplier,
    string Reason,
    string Status,
    Guid? ApprovedBy,
    DateTime? ApprovedAt,
    string? RejectionReason
);
