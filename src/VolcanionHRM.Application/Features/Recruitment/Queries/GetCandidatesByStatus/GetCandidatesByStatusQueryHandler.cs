using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Recruitment.Commands.CreateCandidate;

namespace VolcanionHRM.Application.Features.Recruitment.Queries.GetCandidatesByStatus;

public class GetCandidatesByStatusQueryHandler : IRequestHandler<GetCandidatesByStatusQuery, Result<PagedResult<CandidateResponse>>>
{
    private readonly ICandidateRepository _candidateRepository;

    public GetCandidatesByStatusQueryHandler(ICandidateRepository candidateRepository)
    {
        _candidateRepository = candidateRepository;
    }

    public async Task<Result<PagedResult<CandidateResponse>>> Handle(GetCandidatesByStatusQuery request, CancellationToken cancellationToken)
    {
        var (candidates, totalCount) = await _candidateRepository.GetPagedAsync(
            request.Page,
            request.PageSize,
            null,
            request.Status,
            request.JobPositionId,
            cancellationToken);

        var response = candidates.Select(c => new CandidateResponse(
            c.Id,
            c.FullName,
            c.Email,
            c.PhoneNumber,
            c.AppliedPosition,
            c.Source.ToString(),
            c.Status.ToString(),
            c.CurrentStage,
            c.ApplicationDate,
            c.AssignedRecruiter,
            c.OverallRating
        )).ToList();

        var pagedResult = new PagedResult<CandidateResponse>(
            response,
            totalCount,
            request.Page,
            request.PageSize
        );

        return Result<PagedResult<CandidateResponse>>.Success(pagedResult);
    }
}
