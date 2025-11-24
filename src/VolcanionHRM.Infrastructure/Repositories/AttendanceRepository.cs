using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Application.Common.Interfaces.Repositories;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Repositories;

public class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
{
    public AttendanceRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Attendance?> GetTodayAttendanceAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        return await DbSet
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId &&
                                      a.CheckInAt.Date == today,
                                 cancellationToken);
    }

    public async Task<IEnumerable<Attendance>> GetByEmployeeIdAsync(
        Guid employeeId,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.Where(a => a.EmployeeId == employeeId);

        if (from.HasValue)
        {
            query = query.Where(a => a.CheckInAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(a => a.CheckInAt <= to.Value);
        }

        return await query.OrderByDescending(a => a.CheckInAt).ToListAsync(cancellationToken);
    }
}
