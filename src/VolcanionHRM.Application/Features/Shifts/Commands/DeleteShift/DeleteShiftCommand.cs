using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.Shifts.Commands.DeleteShift;

public record DeleteShiftCommand(Guid Id) : IRequest<Result<bool>>;
