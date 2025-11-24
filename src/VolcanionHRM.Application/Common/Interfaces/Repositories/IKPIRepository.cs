using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IKPIRepository : IRepository<KPI>
{
    Task<IEnumerable<KPI>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<KPI>> GetByDepartmentIdAsync(Guid departmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<KPI>> GetByPerformanceReviewIdAsync(Guid performanceReviewId, CancellationToken cancellationToken = default);
    Task<IEnumerable<KPI>> GetActiveDepartmentKPIsAsync(Guid departmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<KPI>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<KPI>> GetByCategoryAsync(KPICategory category, CancellationToken cancellationToken = default);
    Task<IEnumerable<KPI>> GetActiveKPIsAsync(CancellationToken cancellationToken = default);
}
