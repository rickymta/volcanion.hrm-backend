using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.PayrollComponents.Commands.CreatePayrollComponent;

public record CreatePayrollComponentCommand(
    string Code,
    string Name,
    ComponentType Type,
    CalculationType CalculationType,
    decimal Value,
    bool IsTaxable,
    bool IsStatutory,
    string? Description
) : IRequest<Result<PayrollComponentResponse>>;

public record PayrollComponentResponse(
    Guid Id,
    string Code,
    string Name,
    string Type,
    string CalculationType,
    decimal Value,
    bool IsTaxable,
    bool IsStatutory,
    bool IsActive
);
