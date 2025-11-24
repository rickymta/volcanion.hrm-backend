using MediatR;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Application.Common.Models;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Features.AuditLogs.Commands.CreateAuditLog;

public class CreateAuditLogCommandHandler : IRequestHandler<CreateAuditLogCommand, Result<Guid>>
{
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAuditLogCommandHandler(
        IAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork)
    {
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateAuditLogCommand request, CancellationToken cancellationToken)
    {
        var auditLog = new AuditLog(
            request.UserId,
            request.UserName,
            request.Action,
            request.Type,
            request.EntityName,
            request.IpAddress
        );

        if (request.EntityId.HasValue)
        {
            auditLog.SetEntityId(request.EntityId.Value);
        }

        if (!string.IsNullOrEmpty(request.OldValues) || !string.IsNullOrEmpty(request.NewValues))
        {
            auditLog.SetValues(request.OldValues, request.NewValues);
        }

        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(auditLog.Id);
    }
}
