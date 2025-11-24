using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Recruitment.Commands.UpdateCandidateStatus;

public record UpdateCandidateStatusCommand(
    Guid Id,
    CandidateStatus Status,
    int? CurrentStage = null
) : IRequest<Result<bool>>;
