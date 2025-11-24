using FluentValidation;

namespace VolcanionHRM.Application.Features.Recruitment.Commands.ScheduleInterview;

public class ScheduleInterviewCommandValidator : AbstractValidator<ScheduleInterviewCommand>
{
    public ScheduleInterviewCommandValidator()
    {
        RuleFor(x => x.CandidateId)
            .NotEmpty().WithMessage("Candidate ID is required");

        RuleFor(x => x.ScheduledDate)
            .NotEmpty().WithMessage("Scheduled date is required")
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Scheduled date cannot be in the past");

        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("Start time is required");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("End time is required")
            .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time");

        RuleFor(x => x.InterviewerIds)
            .NotEmpty().WithMessage("At least one interviewer is required");

        RuleFor(x => x.MeetingLink)
            .MaximumLength(500).WithMessage("Meeting link must not exceed 500 characters");
    }
}
