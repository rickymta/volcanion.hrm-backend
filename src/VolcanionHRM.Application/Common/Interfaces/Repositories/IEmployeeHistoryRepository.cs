using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IEmployeeHistoryRepository : IRepository<EmployeeHistory>
{
    Task<IEnumerable<EmployeeHistory>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<EmployeeHistory>> GetByTypeAsync(Guid employeeId, HistoryType type, CancellationToken cancellationToken = default);
    Task<IEnumerable<EmployeeHistory>> GetByDateRangeAsync(Guid employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<EmployeeHistory?> GetLatestByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
}
