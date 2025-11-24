using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class OvertimeRecordRepository : Repository<OvertimeRecord>, IOvertimeRecordRepository
{
    public OvertimeRecordRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<OvertimeRecord>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(o => o.EmployeeId == employeeId)
            .OrderByDescending(o => o.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<OvertimeRecord>> GetByDateRangeAsync(Guid employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(o => o.EmployeeId == employeeId && 
                       o.Date >= fromDate && 
                       o.Date <= toDate)
            .OrderBy(o => o.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<OvertimeRecord>> GetPendingApprovalsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.Employee)
            .Where(o => o.Status == OvertimeStatus.Pending)
            .OrderBy(o => o.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<OvertimeRecord>> GetByStatusAsync(OvertimeStatus status, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.Employee)
            .Where(o => o.Status == status)
            .OrderByDescending(o => o.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalOvertimeHoursAsync(Guid employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        var total = await DbSet
            .Where(o => o.EmployeeId == employeeId && 
                       o.Date >= fromDate && 
                       o.Date <= toDate &&
                       o.Status == OvertimeStatus.Approved)
            .SumAsync(o => o.Hours, cancellationToken);

        return total;
    }
}
