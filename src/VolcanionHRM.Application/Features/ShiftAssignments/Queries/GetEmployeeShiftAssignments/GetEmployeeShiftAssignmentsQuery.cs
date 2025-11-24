using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.ShiftAssignments.Commands.AssignShift;

namespace VolcanionHRM.Application.Features.ShiftAssignments.Queries.GetEmployeeShiftAssignments;

public record GetEmployeeShiftAssignmentsQuery(
    Guid EmployeeId,
    DateTime? FromDate = null,
    DateTime? ToDate = null
) : IRequest<Result<List<ShiftAssignmentResponse>>>;
