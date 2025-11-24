using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IAttendanceRepository : IRepository<Attendance>
{
    Task<Attendance?> GetTodayAttendanceAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Attendance>> GetByEmployeeIdAsync(Guid employeeId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
}
