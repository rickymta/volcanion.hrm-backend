using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using VolcanionHRM.Application.Common.Interfaces;
using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Interceptors;

public class AuditLogInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditLogInterceptor(
        ICurrentUserService currentUserService,
        IHttpContextAccessor httpContextAccessor)
    {
        _currentUserService = currentUserService;
        _httpContextAccessor = httpContextAccessor;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null)
        {
            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        var auditLogs = new List<AuditLog>();
        var entries = context.ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity &&
                       (e.State == EntityState.Added ||
                        e.State == EntityState.Modified ||
                        e.State == EntityState.Deleted))
            .ToList();

        var userId = _currentUserService.UserId;
        var userName = _currentUserService.UserName ?? "System";
        var ipAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        foreach (var entry in entries)
        {
            var entityName = entry.Entity.GetType().Name;
            var entityId = entry.Entity is BaseEntity baseEntity ? baseEntity.Id : Guid.Empty;
            var action = GetAction(entry.State);
            var auditType = GetAuditType(entry.State);

            var auditLog = new AuditLog(
                userId,
                userName,
                action,
                auditType,
                entityName,
                ipAddress
            );

            if (entityId != Guid.Empty)
            {
                auditLog.SetEntityId(entityId);
            }

            // Capture old and new values for modified entities
            if (entry.State == EntityState.Modified)
            {
                var oldValues = GetOldValues(entry);
                var newValues = GetNewValues(entry);
                auditLog.SetValues(oldValues, newValues);
            }
            else if (entry.State == EntityState.Added)
            {
                var newValues = GetNewValues(entry);
                auditLog.SetValues(null, newValues);
            }

            var userAgent = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString();
            if (!string.IsNullOrEmpty(userAgent))
            {
                auditLog.SetUserAgent(userAgent);
            }

            auditLogs.Add(auditLog);
        }

        // Add audit logs to context
        if (auditLogs.Any())
        {
            await context.Set<AuditLog>().AddRangeAsync(auditLogs, cancellationToken);
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static string GetAction(EntityState state)
    {
        return state switch
        {
            EntityState.Added => "Create",
            EntityState.Modified => "Update",
            EntityState.Deleted => "Delete",
            _ => "Unknown"
        };
    }

    private static AuditType GetAuditType(EntityState state)
    {
        return state switch
        {
            EntityState.Added => AuditType.Create,
            EntityState.Modified => AuditType.Update,
            EntityState.Deleted => AuditType.Delete,
            _ => AuditType.Other
        };
    }

    private static string? GetOldValues(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        var values = new Dictionary<string, object?>();

        foreach (var property in entry.Properties)
        {
            if (property.IsModified)
            {
                values[property.Metadata.Name] = property.OriginalValue;
            }
        }

        return values.Any() ? JsonSerializer.Serialize(values) : null;
    }

    private static string? GetNewValues(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        var values = new Dictionary<string, object?>();

        foreach (var property in entry.Properties)
        {
            if (entry.State == EntityState.Added || property.IsModified)
            {
                values[property.Metadata.Name] = property.CurrentValue;
            }
        }

        return values.Any() ? JsonSerializer.Serialize(values) : null;
    }
}
