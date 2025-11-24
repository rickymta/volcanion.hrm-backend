using FluentValidation;

namespace VolcanionHRM.Application.Features.LeaveRequests.Commands.CreateLeaveRequest;

public class CreateLeaveRequestCommandValidator : AbstractValidator<CreateLeaveRequestCommand>
{
    public CreateLeaveRequestCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required");

        RuleFor(x => x.FromDate)
            .NotEmpty().WithMessage("From date is required")
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("From date cannot be in the past");

        RuleFor(x => x.ToDate)
            .NotEmpty().WithMessage("To date is required")
            .GreaterThanOrEqualTo(x => x.FromDate).WithMessage("To date must be after from date");

        RuleFor(x => x.LeaveType)
            .NotEmpty().WithMessage("Leave type is required");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Reason is required")
            .MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
    }
}
