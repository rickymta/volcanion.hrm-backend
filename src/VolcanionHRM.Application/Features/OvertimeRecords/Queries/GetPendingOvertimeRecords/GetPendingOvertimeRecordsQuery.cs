using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.OvertimeRecords.Commands.CreateOvertimeRecord;

namespace VolcanionHRM.Application.Features.OvertimeRecords.Queries.GetPendingOvertimeRecords;

public record GetPendingOvertimeRecordsQuery : IRequest<Result<List<OvertimeRecordResponse>>>;
