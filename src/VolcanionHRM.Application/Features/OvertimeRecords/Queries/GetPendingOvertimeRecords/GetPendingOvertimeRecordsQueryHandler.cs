using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Application.Features.OvertimeRecords.Commands.CreateOvertimeRecord;

namespace VolcanionHRM.Application.Features.OvertimeRecords.Queries.GetPendingOvertimeRecords;

public class GetPendingOvertimeRecordsQueryHandler : IRequestHandler<GetPendingOvertimeRecordsQuery, Result<List<OvertimeRecordResponse>>>
{
    private readonly IOvertimeRecordRepository _overtimeRepository;

    public GetPendingOvertimeRecordsQueryHandler(IOvertimeRecordRepository overtimeRepository)
    {
        _overtimeRepository = overtimeRepository;
    }

    public async Task<Result<List<OvertimeRecordResponse>>> Handle(GetPendingOvertimeRecordsQuery request, CancellationToken cancellationToken)
    {
        var records = await _overtimeRepository.GetPendingApprovalsAsync(cancellationToken);

        var response = records.Select(r => new OvertimeRecordResponse(
            r.Id,
            r.EmployeeId,
            r.Employee.User.FullName,
            r.Date,
            r.StartTime,
            r.EndTime,
            r.Type.ToString(),
            r.Hours,
            r.Multiplier,
            r.Reason ?? string.Empty,
            r.Status.ToString(),
            r.ApprovedBy,
            r.ApprovedAt,
            r.RejectionReason
        )).ToList();

        return Result<List<OvertimeRecordResponse>>.Success(response);
    }
}
