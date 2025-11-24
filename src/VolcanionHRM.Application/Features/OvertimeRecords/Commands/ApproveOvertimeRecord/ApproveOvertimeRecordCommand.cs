using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.OvertimeRecords.Commands.ApproveOvertimeRecord;

public record ApproveOvertimeRecordCommand(
    Guid Id,
    Guid ApprovedBy
) : IRequest<Result<bool>>;
