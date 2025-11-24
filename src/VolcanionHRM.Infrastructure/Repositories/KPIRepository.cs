using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class KPIRepository : Repository<KPI>, IKPIRepository
{
    public KPIRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<KPI>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(k => k.EmployeeId == employeeId)
            .OrderByDescending(k => k.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<KPI>> GetByDepartmentIdAsync(Guid departmentId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(k => k.DepartmentId == departmentId)
            .OrderByDescending(k => k.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<KPI>> GetByPerformanceReviewIdAsync(Guid performanceReviewId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(k => k.PerformanceReviewId == performanceReviewId)
            .OrderBy(k => k.Category)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<KPI>> GetActiveDepartmentKPIsAsync(Guid departmentId, CancellationToken cancellationToken = default)
    {
        var currentDate = DateTime.UtcNow;
        return await DbSet
            .Where(k => k.DepartmentId == departmentId && 
                       k.Status == KPIStatus.Active &&
                       k.StartDate <= currentDate &&
                       k.EndDate >= currentDate)
            .OrderBy(k => k.Category)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<KPI>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(k => k.StartDate >= fromDate && k.EndDate <= toDate)
            .OrderBy(k => k.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<KPI>> GetByCategoryAsync(KPICategory category, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(k => k.Category == category)
            .OrderByDescending(k => k.StartDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<KPI>> GetActiveKPIsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(k => k.Employee)
            .Include(k => k.Department)
            .Where(k => k.Status == KPIStatus.Active || k.Status == KPIStatus.InProgress)
            .OrderBy(k => k.EndDate)
            .ToListAsync(cancellationToken);
    }
}
