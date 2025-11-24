using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.LeaveRequests.Commands.CreateLeaveRequest;

public record CreateLeaveRequestCommand(
    Guid EmployeeId,
    DateTime FromDate,
    DateTime ToDate,
    string LeaveType,
    string Reason
) : IRequest<Result<LeaveRequestResponse>>;

public record LeaveRequestResponse(
    Guid Id,
    Guid EmployeeId,
    DateTime FromDate,
    DateTime ToDate,
    string LeaveType,
    string Status,
    int TotalDays
);
