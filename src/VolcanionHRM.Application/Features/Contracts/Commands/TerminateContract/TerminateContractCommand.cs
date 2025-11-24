using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Contracts.Commands.TerminateContract;

public record TerminateContractCommand(
    Guid Id,
    DateTime TerminationDate,
    string Reason
) : IRequest<Result<bool>>;
