using MediatR;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Features.AuditLogs.Commands.CreateAuditLog;

public record CreateAuditLogCommand(
    Guid? UserId,
    string? UserName,
    string Action,
    AuditType Type,
    string EntityName,
    string IpAddress,
    Guid? EntityId = null,
    string? OldValues = null,
    string? NewValues = null
) : IRequest<Result<Guid>>;
