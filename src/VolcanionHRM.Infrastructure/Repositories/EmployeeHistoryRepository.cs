using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class EmployeeHistoryRepository : Repository<EmployeeHistory>, IEmployeeHistoryRepository
{
    public EmployeeHistoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<EmployeeHistory>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(h => h.EmployeeId == employeeId)
            .OrderByDescending(h => h.EffectiveDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<EmployeeHistory>> GetByTypeAsync(Guid employeeId, HistoryType type, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(h => h.EmployeeId == employeeId && h.Type == type)
            .OrderByDescending(h => h.EffectiveDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<EmployeeHistory>> GetByDateRangeAsync(Guid employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(h => h.EmployeeId == employeeId && 
                       h.EffectiveDate >= fromDate && 
                       h.EffectiveDate <= toDate)
            .OrderBy(h => h.EffectiveDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<EmployeeHistory?> GetLatestByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(h => h.EmployeeId == employeeId)
            .OrderByDescending(h => h.EffectiveDate)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
