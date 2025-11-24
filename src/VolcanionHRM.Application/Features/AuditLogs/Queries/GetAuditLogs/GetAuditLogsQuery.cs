using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.AuditLogs.Queries.GetAuditLogs;

public record GetAuditLogsQuery(
    Guid? UserId = null,
    string? EntityName = null,
    AuditType? Type = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<AuditLogResponse>>>;

public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);

public record AuditLogResponse(
    Guid Id,
    string EntityName,
    Guid EntityId,
    string Action,
    Guid? UserId,
    string? UserName,
    DateTime Timestamp,
    string? IpAddress
);
