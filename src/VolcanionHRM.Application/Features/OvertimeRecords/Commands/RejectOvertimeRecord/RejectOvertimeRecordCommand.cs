using MediatR;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.OvertimeRecords.Commands.RejectOvertimeRecord;

public record RejectOvertimeRecordCommand(
    Guid Id,
    Guid ApprovedBy,
    string RejectionReason
) : IRequest<Result<bool>>;
