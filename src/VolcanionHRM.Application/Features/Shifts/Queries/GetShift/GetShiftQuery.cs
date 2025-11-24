using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Shifts.Commands.CreateShift;

namespace VolcanionHRM.Application.Features.Shifts.Queries.GetShift;

public record GetShiftQuery(Guid Id) : IRequest<Result<ShiftResponse>>;
