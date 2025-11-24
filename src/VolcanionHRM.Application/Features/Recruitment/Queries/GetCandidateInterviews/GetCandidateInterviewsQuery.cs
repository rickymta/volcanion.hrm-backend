using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Recruitment.Commands.ScheduleInterview;

namespace VolcanionHRM.Application.Features.Recruitment.Queries.GetCandidateInterviews;

public record GetCandidateInterviewsQuery(Guid CandidateId) : IRequest<Result<List<InterviewResponse>>>;
