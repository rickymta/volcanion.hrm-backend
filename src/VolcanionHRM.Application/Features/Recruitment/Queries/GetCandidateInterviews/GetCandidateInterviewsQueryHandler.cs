using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Recruitment.Commands.ScheduleInterview;

namespace VolcanionHRM.Application.Features.Recruitment.Queries.GetCandidateInterviews;

public class GetCandidateInterviewsQueryHandler : IRequestHandler<GetCandidateInterviewsQuery, Result<List<InterviewResponse>>>
{
    private readonly IInterviewRepository _interviewRepository;
    private readonly ICandidateRepository _candidateRepository;

    public GetCandidateInterviewsQueryHandler(
        IInterviewRepository interviewRepository,
        ICandidateRepository candidateRepository)
    {
        _interviewRepository = interviewRepository;
        _candidateRepository = candidateRepository;
    }

    public async Task<Result<List<InterviewResponse>>> Handle(GetCandidateInterviewsQuery request, CancellationToken cancellationToken)
    {
        var candidate = await _candidateRepository.GetByIdAsync(request.CandidateId, cancellationToken);
        if (candidate == null)
        {
            return Result<List<InterviewResponse>>.Failure("Candidate not found");
        }

        var interviews = await _interviewRepository.GetByCandidateIdAsync(request.CandidateId, cancellationToken);

        var response = interviews.Select(i => new InterviewResponse(
            i.Id,
            i.CandidateId,
            i.Candidate.FullName,
            i.Type.ToString(),
            i.ScheduledDate,
            i.StartTime,
            i.EndTime,
            i.Status.ToString(),
            i.Location,
            i.MeetingLink,
            i.InterviewerIds.Length
        )).ToList();

        return Result<List<InterviewResponse>>.Success(response);
    }
}
