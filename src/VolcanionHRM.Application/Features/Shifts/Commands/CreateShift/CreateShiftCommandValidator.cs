using FluentValidation;

namespace VolcanionHRM.Application.Features.Shifts.Commands.CreateShift;

public class CreateShiftCommandValidator : AbstractValidator<CreateShiftCommand>
{
    public CreateShiftCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Shift name is required")
            .MaximumLength(100).WithMessage("Shift name must not exceed 100 characters");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Shift code is required")
            .MaximumLength(20).WithMessage("Shift code must not exceed 20 characters")
            .Matches(@"^[A-Z0-9_-]+$").WithMessage("Shift code must contain only uppercase letters, numbers, hyphens and underscores");

        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("Start time is required");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("End time is required");

        RuleFor(x => x.CheckInGracePeriodMinutes)
            .GreaterThanOrEqualTo(0).WithMessage("Check-in grace period must be non-negative")
            .LessThanOrEqualTo(60).WithMessage("Check-in grace period must not exceed 60 minutes");

        RuleFor(x => x.CheckOutGracePeriodMinutes)
            .GreaterThanOrEqualTo(0).WithMessage("Check-out grace period must be non-negative")
            .LessThanOrEqualTo(60).WithMessage("Check-out grace period must not exceed 60 minutes");

        RuleFor(x => x.BreakDuration)
            .LessThan(TimeSpan.FromHours(4)).When(x => x.BreakDuration.HasValue)
            .WithMessage("Break duration must be less than 4 hours");
    }
}
