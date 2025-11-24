using FluentValidation;

namespace VolcanionHRM.Application.Features.PayrollComponents.Commands.CreatePayrollComponent;

public class CreatePayrollComponentCommandValidator : AbstractValidator<CreatePayrollComponentCommand>
{
    public CreatePayrollComponentCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Component code is required")
            .MaximumLength(50).WithMessage("Code cannot exceed 50 characters")
            .Matches("^[A-Z0-9_]+$").WithMessage("Code must contain only uppercase letters, numbers, and underscores");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Component name is required")
            .MaximumLength(200).WithMessage("Name cannot exceed 200 characters");

        RuleFor(x => x.Value)
            .GreaterThanOrEqualTo(0).WithMessage("Value must be non-negative");
    }
}
