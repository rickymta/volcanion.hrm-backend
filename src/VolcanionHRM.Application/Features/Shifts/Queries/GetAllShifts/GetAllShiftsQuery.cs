using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.Shifts.Commands.CreateShift;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.Shifts.Queries.GetAllShifts;

public record GetAllShiftsQuery(
    bool ActiveOnly = true,
    ShiftType? Type = null
) : IRequest<Result<List<ShiftResponse>>>;
