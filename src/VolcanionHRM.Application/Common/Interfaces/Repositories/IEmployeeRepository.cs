using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByCodeAsync(string employeeCode, CancellationToken cancellationToken = default);
    Task<Employee?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Employee> Items, int TotalCount)> GetPagedAsync(
        int page, 
        int pageSize, 
        string? search = null,
        Guid? departmentId = null,
        CancellationToken cancellationToken = default);
}
