using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class DocumentRepository : Repository<Document>, IDocumentRepository
{
    public DocumentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Document>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(d => d.EmployeeId == employeeId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Document>> GetByTypeAsync(Guid employeeId, DocumentType type, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(d => d.EmployeeId == employeeId && d.Type == type)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Document>> GetExpiringDocumentsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.Employee)
            .Where(d => d.ExpiryDate.HasValue && 
                       d.ExpiryDate.Value >= fromDate && 
                       d.ExpiryDate.Value <= toDate)
            .OrderBy(d => d.ExpiryDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Document>> GetExpiredDocumentsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.Employee)
            .Where(d => d.ExpiryDate.HasValue && d.ExpiryDate.Value < DateTime.UtcNow)
            .OrderBy(d => d.ExpiryDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Document>> GetUnverifiedDocumentsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.Employee)
            .Where(d => !d.IsVerified)
            .OrderBy(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
