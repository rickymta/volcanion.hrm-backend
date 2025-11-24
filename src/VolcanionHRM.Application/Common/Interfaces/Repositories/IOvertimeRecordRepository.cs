using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IOvertimeRecordRepository : IRepository<OvertimeRecord>
{
    Task<IEnumerable<OvertimeRecord>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<OvertimeRecord>> GetByDateRangeAsync(Guid employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<OvertimeRecord>> GetPendingApprovalsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<OvertimeRecord>> GetByStatusAsync(OvertimeStatus status, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalOvertimeHoursAsync(Guid employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
}
