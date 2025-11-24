using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IContractRepository : IRepository<Contract>
{
    Task<Contract?> GetByContractNumberAsync(string contractNumber, CancellationToken cancellationToken = default);
    Task<IEnumerable<Contract>> GetActiveContractsByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Contract>> GetExpiringContractsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<Contract>> GetContractsByTypeAsync(ContractType type, CancellationToken cancellationToken = default);
    Task<bool> ContractNumberExistsAsync(string contractNumber, CancellationToken cancellationToken = default);
}
