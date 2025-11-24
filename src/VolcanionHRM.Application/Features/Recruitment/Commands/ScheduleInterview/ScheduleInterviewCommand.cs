using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Recruitment.Commands.ScheduleInterview;

public record ScheduleInterviewCommand(
    Guid CandidateId,
    InterviewType Type,
    DateTime ScheduledDate,
    TimeSpan StartTime,
    TimeSpan EndTime,
    string? Location,
    string? MeetingLink,
    List<Guid> InterviewerIds,
    string? Notes
) : IRequest<Result<InterviewResponse>>;

public record InterviewResponse(
    Guid Id,
    Guid CandidateId,
    string CandidateName,
    string Type,
    DateTime ScheduledDate,
    TimeSpan StartTime,
    TimeSpan EndTime,
    string Status,
    string? Location,
    string? MeetingLink,
    int InterviewerCount
);
