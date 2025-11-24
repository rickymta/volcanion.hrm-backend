using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.KPIs.Commands.UpdateKPIProgress;

public record UpdateKPIProgressCommand(
    Guid Id,
    decimal ActualValue
) : IRequest<Result<bool>>;
