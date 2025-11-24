using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Recruitment.Commands.CreateCandidate;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Recruitment.Queries.GetCandidatesByStatus;

public record GetCandidatesByStatusQuery(
    CandidateStatus? Status = null,
    Guid? JobPositionId = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<CandidateResponse>>>;

public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);
