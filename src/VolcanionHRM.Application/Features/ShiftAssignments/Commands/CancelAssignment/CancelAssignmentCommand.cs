using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.ShiftAssignments.Commands.CancelAssignment;

public record CancelAssignmentCommand(
    Guid Id,
    string? Reason = null
) : IRequest<Result<bool>>;
