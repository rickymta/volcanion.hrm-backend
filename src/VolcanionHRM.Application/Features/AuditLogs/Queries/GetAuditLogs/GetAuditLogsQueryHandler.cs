using MediatR;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;

namespace VolcanionHRM.Application.Features.AuditLogs.Queries.GetAuditLogs;

public class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, Result<PagedResult<AuditLogResponse>>>
{
    private readonly IAuditLogRepository _auditLogRepository;

    public GetAuditLogsQueryHandler(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public async Task<Result<PagedResult<AuditLogResponse>>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var (logs, totalCount) = await _auditLogRepository.GetPagedAsync(
            request.Page,
            request.PageSize,
            request.UserId,
            request.Type,
            request.EntityName,
            cancellationToken);

        var response = logs.Select(l => new AuditLogResponse(
            l.Id,
            l.EntityName,
            l.EntityId ?? Guid.Empty,
            l.Action,
            l.UserId,
            l.UserName,
            l.Timestamp,
            l.IpAddress
        )).ToList();

        var pagedResult = new PagedResult<AuditLogResponse>(
            response,
            totalCount,
            request.Page,
            request.PageSize
        );

        return Result<PagedResult<AuditLogResponse>>.Success(pagedResult);
    }
}
