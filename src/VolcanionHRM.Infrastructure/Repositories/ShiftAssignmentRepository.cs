using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class ShiftAssignmentRepository : Repository<ShiftAssignment>, IShiftAssignmentRepository
{
    public ShiftAssignmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<ShiftAssignment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(sa => sa.Employee)
            .Include(sa => sa.Shift)
            .FirstOrDefaultAsync(sa => sa.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<ShiftAssignment>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(sa => sa.Shift)
            .Where(sa => sa.EmployeeId == employeeId)
            .OrderByDescending(sa => sa.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ShiftAssignment>> GetByShiftIdAsync(Guid shiftId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(sa => sa.Employee)
            .Where(sa => sa.ShiftId == shiftId)
            .OrderByDescending(sa => sa.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ShiftAssignment>> GetByDateRangeAsync(Guid employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(sa => sa.Shift)
            .Where(sa => sa.EmployeeId == employeeId && 
                        sa.Date >= fromDate && 
                        sa.Date <= toDate)
            .OrderBy(sa => sa.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<ShiftAssignment?> GetByEmployeeAndDateAsync(Guid employeeId, DateTime date, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(sa => sa.Shift)
            .FirstOrDefaultAsync(sa => sa.EmployeeId == employeeId && sa.Date.Date == date.Date, cancellationToken);
    }

    public async Task<IEnumerable<ShiftAssignment>> GetActiveAssignmentsAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(sa => sa.Employee)
            .Include(sa => sa.Shift)
            .Where(sa => sa.Date.Date == date.Date && sa.Status == AssignmentStatus.Scheduled)
            .OrderBy(sa => sa.Shift.StartTime)
            .ToListAsync(cancellationToken);
    }
}
