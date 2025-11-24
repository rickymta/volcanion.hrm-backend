using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.Recruitment.Commands.ScheduleInterview;

public class ScheduleInterviewCommandHandler : IRequestHandler<ScheduleInterviewCommand, Result<InterviewResponse>>
{
    private readonly IInterviewRepository _interviewRepository;
    private readonly ICandidateRepository _candidateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ScheduleInterviewCommandHandler(
        IInterviewRepository interviewRepository,
        ICandidateRepository candidateRepository,
        IUnitOfWork unitOfWork)
    {
        _interviewRepository = interviewRepository;
        _candidateRepository = candidateRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<InterviewResponse>> Handle(ScheduleInterviewCommand request, CancellationToken cancellationToken)
    {
        var candidate = await _candidateRepository.GetByIdAsync(request.CandidateId, cancellationToken);
        if (candidate == null)
        {
            return Result<InterviewResponse>.Failure("Candidate not found");
        }

        var interview = new Interview(
            request.CandidateId,
            request.Type,
            request.ScheduledDate,
            request.StartTime,
            request.EndTime,
            request.InterviewerIds.ToArray()
        );

        await _interviewRepository.AddAsync(interview, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new InterviewResponse(
            interview.Id,
            interview.CandidateId,
            candidate.FullName,
            interview.Type.ToString(),
            interview.ScheduledDate,
            interview.StartTime,
            interview.EndTime,
            interview.Status.ToString(),
            interview.Location,
            interview.MeetingLink,
            interview.InterviewerIds.Length
        );

        return Result<InterviewResponse>.Success(response);
    }
}
