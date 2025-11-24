using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IShiftAssignmentRepository : IRepository<ShiftAssignment>
{
    Task<IEnumerable<ShiftAssignment>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ShiftAssignment>> GetByShiftIdAsync(Guid shiftId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ShiftAssignment>> GetByDateRangeAsync(Guid employeeId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<ShiftAssignment?> GetByEmployeeAndDateAsync(Guid employeeId, DateTime date, CancellationToken cancellationToken = default);
    Task<IEnumerable<ShiftAssignment>> GetActiveAssignmentsAsync(DateTime date, CancellationToken cancellationToken = default);
}
