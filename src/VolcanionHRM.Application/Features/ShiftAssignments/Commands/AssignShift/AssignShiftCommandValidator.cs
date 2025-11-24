using FluentValidation;

namespace VolcanionHRM.Application.Features.ShiftAssignments.Commands.AssignShift;

public class AssignShiftCommandValidator : AbstractValidator<AssignShiftCommand>
{
    public AssignShiftCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required");

        RuleFor(x => x.ShiftId)
            .NotEmpty().WithMessage("Shift ID is required");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required");

        RuleFor(x => x.AssignedBy)
            .NotEmpty().WithMessage("Assigned by is required");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.Date)
            .When(x => x.EndDate.HasValue)
            .WithMessage("End date must be after start date");

        RuleFor(x => x.Pattern)
            .NotNull()
            .When(x => x.EndDate.HasValue)
            .WithMessage("Recurrence pattern is required when end date is specified");
    }
}
